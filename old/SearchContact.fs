
module ContactManagementSystem.SearchContact

open System
open ContactManagementSystem.Models

type SearchCriteria =
    | ByName of string
    | ByPhone of string


let searchWith (predicate: Contact -> bool) (contacts: Contact list) : Contact list =
    List.filter predicate contacts

let private containsIgnoreCase (part: string) (text: string) =
    text.Contains(part, StringComparison.OrdinalIgnoreCase)

let private cleanQuery (query: string) =
    if isNull query then "" else query.Trim()


let private digitsOnly (text: string) =
    cleanQuery text |> String.filter Char.IsDigit



let searchByName (query: string) (contacts: Contact list) : Contact list =
    let q = cleanQuery query
    contacts |> searchWith (fun c -> containsIgnoreCase q c.Name)

let tryFindByExactName (name: string) (contacts: Contact list) : Contact option =
    let n = cleanQuery name
    contacts |> List.tryFind (fun c -> String.Equals(c.Name, n, StringComparison.OrdinalIgnoreCase))


let searchByPhone (query: string) (contacts: Contact list) : Contact list =
    match cleanQuery query, digitsOnly query with
    | "", _ -> contacts
    | _, "" -> []
    | _, digits -> contacts |> searchWith (fun c -> c.Phone.Contains digits)


let tryFindByPhone (phone: string) (contacts: Contact list) : Contact option =
    let p = digitsOnly phone
    contacts |> List.tryFind (fun c -> c.Phone = p)


let tryFindById (id: int) (contacts: Contact list) : Contact option =
    contacts |> List.tryFind (fun c -> c.Id = id)


let findById (id: int) (contacts: Contact list) : Result<Contact, ContactError> =
    if contacts |> List.exists (fun c -> c.Id = id) then
        Ok(contacts |> List.find (fun c -> c.Id = id))
    else
        Error(ContactNotFound id)

let search (criteria: SearchCriteria) (contacts: Contact list) : Contact list =
    match criteria with
    | ByName query -> searchByName query contacts
    | ByPhone query -> searchByPhone query contacts


let describeResults (results: Contact list) : string =
    match results with
    | [] -> "No contact found."
    | [ single ] -> sprintf "1 contact found: %s" single.Name
    | many -> sprintf "%d contacts found." (List.length many)
