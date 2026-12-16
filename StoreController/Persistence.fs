module StoreContoller.Persistence

open System.IO
open System.Text.Json
open Domain


let private jsonOptions = JsonSerializerOptions(WriteIndented = true)

// Builds a contact store from an array of contacts
let buildStore (contacts: Contact array) : ContactStore = {
    ById = contacts |> Array.map (fun c -> c.Id, c) |> Map.ofArray
    ByPhone = contacts |> Array.map (fun c -> c.PhoneNumber, c) |> Map.ofArray
    Items = contacts
}

// Convert the json files into ConstactStore
let fromJson (json: string) : ContactStore = 
    match JsonSerializer.Deserialize<Contact array>(json, jsonOptions) with
    | null -> buildStore [||]
    | arr -> buildStore arr


let toJson (source : JsonSource) : string =
    let contactsArray= 
        match source with
        | FromArray arr-> arr
        | FromIdMap map -> map |> Map.values |> Seq.toArray
        | FromPhoneMap map -> map |> Map.values |> Seq.toArray

    JsonSerializer.Serialize(contactsArray, jsonOptions)


// Reads the json file and returns a ContactStore
let readFromFile (filePath: string) : ContactStore = 
    if File.Exists(filePath) then
        File.ReadAllText(filePath) |> fromJson
    else
        buildStore [||]


// Write the structure into json
let writeToFile (filePath: string) (source: JsonSource) : unit =
    source|> toJson |> fun json -> File.WriteAllText(filePath, json)
