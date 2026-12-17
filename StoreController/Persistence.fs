module StoreController.Persistence

open System
open System.IO
open System.Text
open System.Text.Json
open Domain


let private jsonOptions = JsonSerializerOptions(WriteIndented = true)
let trashRetentionDays = 30

// Builds a contact store from an array of contacts
let buildStore (contacts: Contact array) : ContactStore = {
    ById = contacts |> Array.map (fun c -> c.Id, c) |> Map.ofArray
    ByPhone = contacts |> Array.map (fun c -> c.PhoneNumber, c) |> Map.ofArray
    Items = contacts
}

let emptyStore : ContactStore = buildStore [||]

let private hasDuplicates (key: Contact -> string) (contacts: Contact array) : bool =
    (contacts |> Array.distinctBy key |> Array.length) <> contacts.Length

// Makes sure the loaded contacts can be indexed without silently losing data
let private checkIntegrity (contacts: Contact array) : Result<Contact array, StoreError> =
    match contacts with
    | arr when arr |> Array.exists (fun c -> obj.ReferenceEquals(c, null)) ->
        Error (PersistenceError "The contacts file contains an empty contact entry.")
    | arr when hasDuplicates (fun c -> c.Id) arr ->
        Error (PersistenceError "The contacts file contains duplicate contact IDs.")
    | arr when hasDuplicates (fun c -> c.PhoneNumber) arr ->
        Error (PersistenceError "The contacts file contains duplicate phone numbers.")
    | arr -> Ok arr

// Convert the json text into a ContactStore
let fromJson (json: string) : Result<ContactStore, StoreError> =
    try
        match JsonSerializer.Deserialize<Contact array>(json, jsonOptions) with
        | null -> Ok emptyStore
        | arr -> arr |> checkIntegrity |> Result.map buildStore
    with :? JsonException as ex ->
        Error (PersistenceError (sprintf "The contacts file is not valid JSON: %s" ex.Message))


let toJson (source : JsonSource) : string =
    let contactsArray=
        match source with
        | FromArray arr-> arr
        | FromIdMap map -> map |> Map.values |> Seq.toArray
        | FromPhoneMap map -> map |> Map.values |> Seq.toArray

    JsonSerializer.Serialize(contactsArray, jsonOptions)

let private writeTextAtomic (filePath: string) (content: string) : Result<unit, StoreError> =
    try
        let fullPath = Path.GetFullPath(filePath)
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)) |> ignore
        let tempPath = fullPath + ".tmp"
        File.WriteAllText(tempPath, content)
        File.Move(tempPath, fullPath, true)
        Ok ()
    with
    | :? IOException
    | :? UnauthorizedAccessException as ex ->
        Error (PersistenceError (sprintf "Could not save %s: %s" filePath ex.Message))

// Reads the json file and returns a ContactStore (empty store when the file does not exist yet)
let readFromFile (filePath: string) : Result<ContactStore, StoreError> =
    try
        if File.Exists(filePath) then
            File.ReadAllText(filePath) |> fromJson
        else
            Ok emptyStore
    with
    | :? IOException
    | :? UnauthorizedAccessException as ex ->
        Error (PersistenceError (sprintf "Could not read %s: %s" filePath ex.Message))


// Write the structure into json.
// Writes to a temporary file first, then replaces the target, so a crash never leaves a half-written file.
let writeToFile (filePath: string) (source: JsonSource) : Result<unit, StoreError> =
    toJson source |> writeTextAtomic filePath

let trashFilePathFor (contactsFilePath: string) : string =
    let dir = Path.GetDirectoryName(Path.GetFullPath(contactsFilePath))
    Path.Combine(dir, "trash.json")

let trashToJson (items: TrashedContact array) : string =
    JsonSerializer.Serialize(items, jsonOptions)

let trashFromJson (json: string) : Result<TrashedContact array, StoreError> =
    try
        match JsonSerializer.Deserialize<TrashedContact array>(json, jsonOptions) with
        | null -> Ok [||]
        | arr when arr |> Array.exists (fun item -> obj.ReferenceEquals(item, null) || obj.ReferenceEquals(item.Contact, null)) ->
            Error (PersistenceError "The trash file contains an empty contact entry.")
        | arr -> Ok arr
    with :? JsonException as ex ->
        Error (PersistenceError (sprintf "The trash file is not valid JSON: %s" ex.Message))

let purgeExpiredTrash (now: DateTimeOffset) (items: TrashedContact array) : TrashedContact array * bool =
    let retained =
        items
        |> Array.filter (fun item -> item.DeletedAt.AddDays(float trashRetentionDays) > now)
    retained, retained.Length <> items.Length

let daysRemainingInTrash (now: DateTimeOffset) (item: TrashedContact) : int =
    let remaining = (item.DeletedAt.AddDays(float trashRetentionDays) - now).TotalDays
    max 0 (int (Math.Ceiling(remaining)))

let readTrashFromFile (filePath: string) : Result<TrashedContact array, StoreError> =
    try
        if File.Exists(filePath) then
            File.ReadAllText(filePath) |> trashFromJson
        else
            Ok [||]
    with
    | :? IOException
    | :? UnauthorizedAccessException as ex ->
        Error (PersistenceError (sprintf "Could not read %s: %s" filePath ex.Message))

let writeTrashToFile (filePath: string) (items: TrashedContact array) : Result<unit, StoreError> =
    trashToJson items |> writeTextAtomic filePath

let private escapeCsv (value: string) : string =
    let safe = if isNull value then "" else value
    if safe.IndexOfAny([| ','; '"'; '\r'; '\n' |]) >= 0 then
        "\"" + safe.Replace("\"", "\"\"") + "\""
    else
        safe

let toCsv (contacts: Contact array) : string =
    let sb = StringBuilder()
    sb.AppendLine("Id,Name,PhoneNumber,Email,PhysicalAddress,IsFavorite") |> ignore
    for c in contacts do
        let email = c.Email |> Option.defaultValue ""
        let address = c.PhysicalAddress |> Option.defaultValue ""
        let fav = if c.IsFavorite then "true" else "false"
        sb.AppendLine(
            String.Join(
                ",",
                [| escapeCsv c.Id
                   escapeCsv c.Name
                   escapeCsv c.PhoneNumber
                   escapeCsv email
                   escapeCsv address
                   fav |]))
        |> ignore
    sb.ToString()

let exportContactsToFile (filePath: string) (contacts: Contact array) : Result<unit, StoreError> =
    if Path.GetExtension(filePath).Equals(".csv", StringComparison.OrdinalIgnoreCase) then
        toCsv contacts |> writeTextAtomic filePath
    else
        FromArray contacts |> toJson |> writeTextAtomic filePath

let importEntriesFromJson (json: string) : Result<ImportEntry array, StoreError> =
    try
        match JsonSerializer.Deserialize<Contact array>(json, jsonOptions) with
        | null -> Ok [||]
        | arr when arr |> Array.exists (fun c -> obj.ReferenceEquals(c, null)) ->
            Error (PersistenceError "The import file contains an empty contact entry.")
        | arr ->
            arr
            |> Array.map (fun c ->
                { Data =
                    { Name = c.Name
                      PhoneNumber = c.PhoneNumber
                      Email = c.Email
                      PhysicalAddress = c.PhysicalAddress }
                  IsFavorite = c.IsFavorite })
            |> Ok
    with :? JsonException as ex ->
        Error (PersistenceError (sprintf "The import file is not valid JSON: %s" ex.Message))

let readImportFile (filePath: string) : Result<ImportEntry array, StoreError> =
    try
        if File.Exists(filePath) then
            File.ReadAllText(filePath) |> importEntriesFromJson
        else
            Error (PersistenceError (sprintf "File not found: %s" filePath))
    with
    | :? IOException
    | :? UnauthorizedAccessException as ex ->
        Error (PersistenceError (sprintf "Could not read %s: %s" filePath ex.Message))
