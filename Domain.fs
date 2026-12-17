module Domain

open System

type Contact = {
    Id: string
    Name: string
    PhoneNumber: string
    Email: string option
    PhysicalAddress: string option
    IsFavorite: bool
}

type ContactData = {
    Name: string
    PhoneNumber: string
    Email: string option
    PhysicalAddress: string option
}

type ContactStore = {
    ById: Map<string, Contact>
    ByPhone: Map<string, Contact>
    Items: Contact array
}

type LookupKey = 
    | Id of string
    | Phone of string

type SearchQuery =
    | All
    | ByName of string
    | ByPhone of string
    | ByEmail of string

type SortOrder =
    | Default
    | NewestFirst
    | NameAsc
    | NameDesc

type ContactTab =
    | AllTab
    | FavoritesTab
    | TrashTab

type TrashedContact = {
    Contact: Contact
    DeletedAt: DateTimeOffset
}

type ImportEntry = {
    Data: ContactData
    IsFavorite: bool
}

type ImportSummary = {
    ImportedCount: int
    SkippedCount: int
    Errors: string list
}

type JsonSource = 
    | FromArray of Contact array
    | FromIdMap of Map<string, Contact>
    | FromPhoneMap of Map<string, Contact>

type StoreError =
    | NotFound of LookupKey
    | ValidationErrors of string list
    | PersistenceError of string
