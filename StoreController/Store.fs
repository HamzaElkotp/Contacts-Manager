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
         }

         Ok {
            ById =
               store.ById
               |> Map.add updated.Id updated
            ByPhone =
               otherPhones
               |> Map.add updated.PhoneNumber updated
            Items =
               store.Items
               |> Array.map (fun c -> if c.Id = old.Id then updated else c)
         }

let private cleanQuery (text: string) : string =
   if isNull text then "" else text.Trim()

let private searchBy (predicate: string -> Contact -> bool) (text: string) (store: ContactStore) : Contact array =
   let q = cleanQuery text
   if q = "" then store.Items
   else store.Items |> Array.filter (predicate q)

let searchContacts (query: SearchQuery) (store: ContactStore) : Contact array =
   match query with
   | All -> store.Items
   | ByName text -> searchBy (fun q c -> c.Name.Contains(q, StringComparison.OrdinalIgnoreCase)) text store
   | ByPhone text -> searchBy (fun q c -> c.PhoneNumber.Contains(q, StringComparison.Ordinal)) text store