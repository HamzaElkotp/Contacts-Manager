
module ContactManagementSystem.DeleteContact

open ContactManagementSystem.Models
open ContactManagementSystem.SearchContact

let deleteContact (id: int) (book: ContactBook) : Result<ContactBook * Contact, ContactError> =
    match tryFindById id book.Contacts with
    | None -> Error(ContactNotFound id)
    | Some removed ->
        let remaining = book.Contacts |> List.filter (fun c -> c.Id <> id)
        Ok({ book with Contacts = remaining }, removed)
