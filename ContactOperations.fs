module Contacts_management.ContactOperations

open System

type SearchField =
    | Name
    | Phone

let sampleContacts =
    [ { Id = 1; FullName = "Maya Hassan"; PhoneNumber = "+20 100 000 0101"; EmailAddress = "maya.hassan@example.com"; PhysicalAddress = "Maadi, Cairo" }
      { Id = 2; FullName = "Omar Khalil"; PhoneNumber = "+20 100 000 0102"; EmailAddress = "omar.khalil@example.com"; PhysicalAddress = "Heliopolis, Cairo" }
      { Id = 3; FullName = "Nour El-Sayed"; PhoneNumber = "+20 100 000 0103"; EmailAddress = "nour.elsayed@example.com"; PhysicalAddress = "Zamalek, Cairo" }
      { Id = 4; FullName = "Karim Nabil"; PhoneNumber = "+20 100 000 0104"; EmailAddress = "karim.nabil@example.com"; PhysicalAddress = "Nasr City, Cairo" }
      { Id = 5; FullName = "Salma Farouk"; PhoneNumber = "+20 100 000 0105"; EmailAddress = "salma.farouk@example.com"; PhysicalAddress = "Dokki, Giza" }
      { Id = 6; FullName = "Youssef Adel"; PhoneNumber = "+20 100 000 0106"; EmailAddress = "youssef.adel@example.com"; PhysicalAddress = "New Cairo" } ]
    |> List.map (fun contact -> contact.Id, contact)
    |> Map.ofList

let hasRequiredFields (contact: Contact) =
    [ contact.FullName
      contact.PhoneNumber
      contact.EmailAddress
      contact.PhysicalAddress ]
    |> List.forall (fun value -> not (String.IsNullOrWhiteSpace(value)))

let addContact (contact: Contact) (contacts: Map<int, Contact>) =
    let existingIds = contacts |> Map.toList |> List.map fst

    let nextId =
        match existingIds with
        | [] -> 1
        | ids -> List.max ids + 1

    let contactWithId = { contact with Id = nextId }
    Map.add nextId contactWithId contacts

let searchContacts (searchField: SearchField) (searchText: string) (contacts: Map<int, Contact>) =
    let searchText = searchText.Trim()

    contacts
    |> Map.toList
    |> List.filter (fun (_, contact) ->
        let valueToSearch =
            match searchField with
            | Name -> contact.FullName
            | Phone -> contact.PhoneNumber

        String.IsNullOrWhiteSpace(searchText)
        || valueToSearch.Contains(searchText, StringComparison.CurrentCultureIgnoreCase))

let updateContact (contactId: int) (updatedContact: Contact) (contacts: Map<int, Contact>) =
    match Map.tryFind contactId contacts with
    | Some _ -> Map.add contactId { updatedContact with Id = contactId } contacts
    | None -> contacts

let deleteContact (contactId: int) (contacts: Map<int, Contact>) =
    Map.remove contactId contacts
