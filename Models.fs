module ContactManagementSystem.Models

type Contact =
    { Id: int
      Name: string
      Phone: string
      Email: string option }

type ContactBook =
    { Contacts: Contact list
      NextId: int }

type ContactError =
    | EmptyName
    | NameTooLong of maxLength: int
    | InvalidPhone of message: string
    | InvalidEmail of message: string
    | ContactNotFound of id: int

let emptyBook: ContactBook = { Contacts = []; NextId = 1 }

let generateId (book: ContactBook) : int * ContactBook =
    book.NextId, { book with NextId = book.NextId + 1 }

let createContact (id: int) (name: string) (phone: string) (email: string option) : Contact =
    { Id = id; Name = name; Phone = phone; Email = email }

let allContacts (book: ContactBook) : Contact list = book.Contacts

let contactCount (book: ContactBook) : int = List.length book.Contacts

let formatContact (c: Contact) : string =
    let email = c.Email |> Option.defaultValue "-"
    sprintf "#%d | %s | %s | %s" c.Id c.Name c.Phone email

let errorMessage (error: ContactError) : string =
    match error with
    | EmptyName -> "Name cannot be empty."
    | NameTooLong maxLength -> sprintf "Name cannot be longer than %d characters." maxLength
    | InvalidPhone message -> message
    | InvalidEmail message -> message
    | ContactNotFound id -> sprintf "No contact found with ID %d." id