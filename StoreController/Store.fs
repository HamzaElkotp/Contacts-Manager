module StoreController.Store

open Domain
open System
open ContactValidation

let generateId () : string = Guid.NewGuid().ToString()

let private phonesOf (phoneMap: Map<string, Contact>) : Set<string> =
   phoneMap |> Map.keys |> Set.ofSeq

let findContact (key: LookupKey) (store: ContactStore) : Result<Contact, StoreError> =
   let found =
      match key with
      | Id id -> Map.tryFind id store.ById
      | Phone phone -> Map.tryFind phone store.ByPhone

   match found with
   | Some contact -> Ok contact
   | None -> Error (NotFound key)


let addContact (data: ContactData) (store: ContactStore) : Result<ContactStore, StoreError> =
   let validationResult: Result<ContactData,string list> = validateContact data (phonesOf store.ByPhone)

   match validationResult with
   | Error errs -> Error (ValidationErrors errs)
   | Ok validData ->
      let contact : Contact = {
         Id = generateId ()
         Name = validData.Name
         PhoneNumber = validData.PhoneNumber
         Email = validData.Email
         PhysicalAddress = validData.PhysicalAddress
         IsFavorite = false
      }
      Ok {
         ById = Map.add contact.Id contact store.ById
         ByPhone = Map.add contact.PhoneNumber contact store.ByPhone
         Items = Array.append store.Items [| contact |]
      }

let deleteContact (key: LookupKey) (store: ContactStore) :  Result<ContactStore, StoreError> =
   match findContact key store with
   | Error err -> Error err
   | Ok target ->
      Ok {
         ById = Map.remove target.Id store.ById
         ByPhone = Map.remove target.PhoneNumber store.ByPhone
         Items = store.Items |> Array.filter (fun c -> c.Id <> target.Id)
      }

let private replaceInStore (old: Contact) (updated: Contact) (store: ContactStore) : ContactStore =
   let otherPhones: Map<string,Contact> = Map.remove old.PhoneNumber store.ByPhone
   {
      ById = Map.add updated.Id updated store.ById
      ByPhone = Map.add updated.PhoneNumber updated otherPhones
      Items = store.Items |> Array.map (fun c -> if c.Id = old.Id then updated else c)
   }

let replaceContact (key: LookupKey) (updatedData: ContactData) (store: ContactStore) : Result<ContactStore, StoreError> =
   match findContact key store with
   | Error (err: StoreError) -> Error err
   | Ok (old: Contact) ->
      let otherPhones: Map<string,Contact> = Map.remove old.PhoneNumber store.ByPhone

      match validateContact updatedData (phonesOf otherPhones) with
      | Error (errs: string list) -> Error (ValidationErrors errs)
      | Ok (validData: ContactData) ->
         let updated : Contact = {
            Id = old.Id
            Name = validData.Name
            PhoneNumber = validData.PhoneNumber
            Email = validData.Email
            PhysicalAddress = validData.PhysicalAddress
            IsFavorite = old.IsFavorite
         }
         Ok (replaceInStore old updated store)

let setFavorite (key: LookupKey) (isFavorite: bool) (store: ContactStore) : Result<ContactStore, StoreError> =
   match findContact key store with
   | Error err -> Error err
   | Ok old -> Ok (replaceInStore old { old with IsFavorite = isFavorite } store)

let toggleFavorite (key: LookupKey) (store: ContactStore) : Result<ContactStore, StoreError> =
   match findContact key store with
   | Error err -> Error err
   | Ok old -> Ok (replaceInStore old { old with IsFavorite = not old.IsFavorite } store)

let unfavoriteAll (store: ContactStore) : ContactStore =
   store.Items
   |> Array.map (fun c -> { c with IsFavorite = false })
   |> Persistence.buildStore

let deleteContactsByIds (ids: Set<string>) (store: ContactStore) : ContactStore =
   store.Items
   |> Array.filter (fun c -> not (Set.contains c.Id ids))
   |> Persistence.buildStore

let restoreContact (contact: Contact) (store: ContactStore) : Result<ContactStore, StoreError> =
   let data: ContactData = {
      Name = contact.Name
      PhoneNumber = contact.PhoneNumber
      Email = contact.Email
      PhysicalAddress = contact.PhysicalAddress
   }
   match validateContact data (phonesOf store.ByPhone) with
   | Error errs -> Error (ValidationErrors errs)
   | Ok validData ->
      let restoredId =
         if Map.containsKey contact.Id store.ById then generateId ()
         else contact.Id
      let restored : Contact = {
         Id = restoredId
         Name = validData.Name
         PhoneNumber = validData.PhoneNumber
         Email = validData.Email
         PhysicalAddress = validData.PhysicalAddress
         IsFavorite = contact.IsFavorite
      }
      Ok {
         ById = Map.add restored.Id restored store.ById
         ByPhone = Map.add restored.PhoneNumber restored store.ByPhone
         Items = Array.append store.Items [| restored |]
      }

let importContacts
    (forceFavorite: bool)
    (entries: ImportEntry array)
    (store: ContactStore)
    : ContactStore * ImportSummary =

    let step (accStore: ContactStore, imported: int, skipped: int, errors: string list) (index: int) (entry: ImportEntry) =
        let fav = forceFavorite || entry.IsFavorite
        match addContact entry.Data accStore with
        | Ok nextStore ->
            let added = nextStore.Items.[nextStore.Items.Length - 1]
            let finalStore =
                if fav && not added.IsFavorite then
                    replaceInStore added { added with IsFavorite = true } nextStore
                else
                    nextStore
            finalStore, imported + 1, skipped, errors
        | Error err ->
            let label =
                if String.IsNullOrWhiteSpace(entry.Data.Name) then sprintf "Entry #%d" (index + 1)
                else sprintf "Entry #%d (%s)" (index + 1) (entry.Data.Name.Trim())
            let detail =
                match err with
                | ValidationErrors errs -> String.concat "; " errs
                | other -> sprintf "%A" other
            accStore, imported, skipped + 1, (sprintf "%s: %s" label detail) :: errors

    let finalStore, importedCount, skippedCount, revErrors =
        entries
        |> Array.mapi (fun i entry -> i, entry)
        |> Array.fold (fun acc (i, entry) -> step acc i entry) (store, 0, 0, [])

    let summary =
        { ImportedCount = importedCount
          SkippedCount = skippedCount
          Errors = List.rev revErrors }

    finalStore, summary

let private cleanQuery (text: string) : string =
   if isNull text then "" else text.Trim()

let private searchArray (predicate: string -> Contact -> bool) (text: string) (contacts: Contact array) : Contact array =
   let q = cleanQuery text
   if q = "" then contacts
   else contacts |> Array.filter (predicate q)

let filterContacts (query: SearchQuery) (contacts: Contact array) : Contact array =
   match query with
   | All -> contacts
   | ByName text -> searchArray (fun q c -> c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) text contacts
   | ByPhone text -> searchArray (fun q c -> c.PhoneNumber.Contains(q, StringComparison.Ordinal)) text contacts
   | ByEmail text ->
      searchArray
         (fun q c -> c.Email |> Option.exists (fun email -> email.Contains(q, StringComparison.OrdinalIgnoreCase)))
         text
         contacts

let searchContacts (query: SearchQuery) (store: ContactStore) : Contact array =
   filterContacts query store.Items

let sortContacts (order: SortOrder) (contacts: Contact array) : Contact array =
   match order with
   | Default -> contacts
   | NewestFirst -> Array.rev contacts
   | NameAsc -> contacts |> Array.sortWith (fun a b -> String.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase))
   | NameDesc -> contacts |> Array.sortWith (fun a b -> String.Compare(b.Name, a.Name, StringComparison.OrdinalIgnoreCase))