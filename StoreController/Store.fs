module StoreContoller.Store

open Domain

let findContact (key: LookupKey) (store: ContactStore) : Contact option =
   match key with
   | Id id -> Map.tryFind id store.ById
   | Phone phone -> Map.tryFind phone store.ByPhone


let addContact (contact: Contact) (store: ContactStore) : ContactStore = {
   ById = Map.add contact.Id contact store.ById
   ByPhone = Map.add contact.PhoneNumber contact store.ByPhone
   Items = Array.append store.Items [| contact |]
}