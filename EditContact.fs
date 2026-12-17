
module ContactManagementSystem.EditContact

open ContactManagementSystem.Models
open ContactManagementSystem.ContactService
open ContactManagementSystem.SearchContact


type ContactUpdate =
    { NewName: string option
      NewPhone: string option
      NewEmail: string option }

let noChanges: ContactUpdate =
    { NewName = None
      NewPhone = None
      NewEmail = None }


let editContact (id: int) (update: ContactUpdate) (book: ContactBook)
    : Result<ContactBook * Contact, ContactError> =
    match tryFindById id book.Contacts with
    | None -> Error(ContactNotFound id)
    | Some existing ->
        let name = update.NewName |> Option.defaultValue existing.Name
        let phone = update.NewPhone |> Option.defaultValue existing.Phone

        let email =
            update.NewEmail
            |> Option.defaultValue (existing.Email |> Option.defaultValue "")

        validateContactInfo name phone email (existingPhones (Some id) book.Contacts)
        |> Result.map (fun (n, p, e) ->
           
            let updated = { existing with Name = n; Phone = p; Email = e }

            let contacts =
                book.Contacts |> List.map (fun c -> if c.Id = id then updated else c)

            { book with Contacts = contacts }, updated)


let updateName (id: int) (newName: string) (book: ContactBook) =
    editContact id { noChanges with NewName = Some newName } book


let updatePhone (id: int) (newPhone: string) (book: ContactBook) =
    editContact id { noChanges with NewPhone = Some newPhone } book

let updateEmail (id: int) (newEmail: string) (book: ContactBook) =
    editContact id { noChanges with NewEmail = Some newEmail } book


let updateAll (id: int) (name: string) (phone: string) (email: string) (book: ContactBook) =
    editContact
        id
        { NewName = Some name
          NewPhone = Some phone
          NewEmail = Some email }
        book
