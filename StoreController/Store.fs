module StoreContoller.Store

open Domain
open System

let generateId () : string = Guid.NewGuid().ToString()

let findContact (key: LookupKey) (store: ContactStore) : Contact option =
   match key with
   | Id id -> Map.tryFind id store.ById
   | Phone phone -> Map.tryFind phone store.ByPhone


let addContact (data: ContactData) (store: ContactStore) : ContactStore =
   let contact : Contact = {
      Id = generateId ()
      Name = data.Name
      PhoneNumber = data.PhoneNumber
      Email = data.Email
   }
   {
      ById = Map.add contact.Id contact store.ById
      ByPhone = Map.add contact.PhoneNumber contact store.ByPhone
      Items = Array.append store.Items [| contact |]
   }

let deleteContact (key: LookupKey) (store: ContactStore) : ContactStore =
   match findContact key store with
   | None -> store
   | Some target -> {
      ById = Map.remove target.Id store.ById
      ByPhone = Map.remove target.PhoneNumber store.ByPhone
      Items = store.Items |> Array.filter (fun c -> c.Id <> target.Id)
   }

let replaceContact (key: LookupKey) (updated: Contact) (store: ContactStore) : ContactStore =
   match findContact key store with
   | None -> store
   | Some old -> {
      ById =
         store.ById
         |> Map.remove old.Id
         |> Map.add updated.Id updated
      ByPhone =
         store.ByPhone
         |> Map.remove old.PhoneNumber
         |> Map.add updated.PhoneNumber updated
      Items =
         store.Items
         |> Array.map (fun c -> if c.Id = old.Id then updated else c)
   }