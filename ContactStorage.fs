namespace Contacts_management

open System
open System.IO
open System.Text.Json

// System.Text.Json works with this simple class through its writable properties.
[<AllowNullLiteral>]
type ContactDto() =
    member val Id = 0 with get, set
    member val FullName = "" with get, set
    member val PhoneNumber = "" with get, set
    member val EmailAddress = "" with get, set
    member val PhysicalAddress = "" with get, set

module ContactStorage =
    let private contactsFilePath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ContactsManager",
            "contacts.json")

    let private jsonOptions = JsonSerializerOptions(WriteIndented = true)

    let saveContacts (contacts: Map<int, Contact>) =
        try
            let folderPath = Path.GetDirectoryName(contactsFilePath)
            Directory.CreateDirectory(folderPath) |> ignore

            let contactDtos =
                contacts
                |> Map.toList
                |> List.map (fun (_, contact) ->
                    let dto = new ContactDto()
                    dto.Id <- contact.Id
                    dto.FullName <- contact.FullName
                    dto.PhoneNumber <- contact.PhoneNumber
                    dto.EmailAddress <- contact.EmailAddress
                    dto.PhysicalAddress <- contact.PhysicalAddress
                    dto)
                |> List.toArray

            let json = JsonSerializer.Serialize(contactDtos, jsonOptions)
            File.WriteAllText(contactsFilePath, json)
            Ok ()
        with error ->
            Error(sprintf "Could not save contacts to %s.\n%s" contactsFilePath error.Message)

    let loadContacts () =
        try
            if File.Exists(contactsFilePath) then
                let json = File.ReadAllText(contactsFilePath)
                let contactDtos = JsonSerializer.Deserialize<ContactDto array>(json)

                if isNull contactDtos then
                    Error(sprintf "The contacts file is empty or invalid:\n%s" contactsFilePath)
                elif contactDtos |> Array.exists isNull then
                    Error(sprintf "The contacts file contains an invalid contact:\n%s" contactsFilePath)
                else
                    let contacts =
                        contactDtos
                        |> Array.map (fun dto ->
                            dto.Id,
                            { Id = dto.Id
                              FullName = dto.FullName
                              PhoneNumber = dto.PhoneNumber
                              EmailAddress = dto.EmailAddress
                              PhysicalAddress = dto.PhysicalAddress })

                    if contacts |> Array.map fst |> Array.distinct |> Array.length <> contacts.Length then
                        Error(sprintf "The contacts file contains duplicate contact IDs:\n%s" contactsFilePath)
                    elif
                        contacts
                        |> Array.exists (fun (_, contact) ->
                            isNull contact.FullName
                            || isNull contact.PhoneNumber
                            || isNull contact.EmailAddress
                            || isNull contact.PhysicalAddress)
                    then
                        Error(sprintf "The contacts file is missing required contact fields:\n%s" contactsFilePath)
                    else
                        Ok(Map.ofArray contacts)
            else
                match saveContacts ContactOperations.sampleContacts with
                | Ok () -> Ok ContactOperations.sampleContacts
                | Error message -> Error message
        with error ->
            Error(sprintf "Could not load contacts from %s.\n%s" contactsFilePath error.Message)
