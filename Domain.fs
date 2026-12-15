module StoreController.Store

type Contact = {
    Id: string
    Name: string
    PhoneNumber: string
    Email: string
}

type ContactStore = {
    ById: Map<string, Contact>
    ByPhone: Map<string, Contact>
    Items: Contact array
}

type LookupKey = 
    | Id of string
    | Phone of string

type JsonSource = 
    | FromArray of Contact array
    | FromIdMap of Map<string, Contact>
    | FromPhoneMap of Map<string, Contact>