module App.ContactService

open System
open System.IO
open Domain
open StoreController

type AppState = {
    Store: ContactStore
    Query: SearchQuery
    SortBy: SortOrder
    FilePath: string
}

type Msg =
    | SetQuery of SearchQuery
    | SetSort of SortOrder
    | AddContact of ContactData
    | UpdateContact of id: string * ContactData
    | DeleteContact of id: string

let defaultFilePath : string =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ContactsManager",
        "contacts.json")

let emptyState (filePath: string) : AppState =
    { Store = Persistence.emptyStore
      Query = All
      SortBy = Default
      FilePath = filePath }

let loadState (filePath: string) : Result<AppState, StoreError> =
    Persistence.readFromFile filePath
    |> Result.map (fun store ->
        { Store = store
          Query = All
          SortBy = Default
          FilePath = filePath })

/// Pure state transition; the boolean indicates whether the store changed and must be persisted.
let applyMsg (msg: Msg) (state: AppState) : Result<AppState * bool, StoreError> =
    match msg with
    | SetQuery query ->
        Ok ({ state with Query = query }, false)
    | SetSort order ->
        Ok ({ state with SortBy = order }, false)
    | AddContact data ->
        Store.addContact data state.Store
        |> Result.map (fun newStore -> { state with Store = newStore; Query = All }, true)
    | UpdateContact (id, data) ->
        Store.replaceContact (Id id) data state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, true)
    | DeleteContact id ->
        Store.deleteContact (Id id) state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, true)

let dispatch (msg: Msg) (state: AppState) : Result<AppState, StoreError> =
    match applyMsg msg state with
    | Error err -> Error err
    | Ok (nextState, false) -> Ok nextState
    | Ok (nextState, true) ->
        Persistence.writeToFile nextState.FilePath (FromArray nextState.Store.Items)
        |> Result.map (fun () -> nextState)

let visibleContacts (state: AppState) : Contact array =
    Store.searchContacts state.Query state.Store
    |> Store.sortContacts state.SortBy

let totalCount (state: AppState) : int =
    state.Store.Items.Length

let tryFindById (id: string) (state: AppState) : Contact option =
    Map.tryFind id state.Store.ById

let toContactData (contact: Contact) : ContactData =
    { Name = contact.Name
      PhoneNumber = contact.PhoneNumber
      Email = contact.Email
      PhysicalAddress = contact.PhysicalAddress }

let formatError (err: StoreError) : string =
    match err with
    | NotFound (Id id) -> sprintf "Contact (%s) was not found." id
    | NotFound (Phone phone) -> sprintf "No contact found with phone number %s." phone
    | ValidationErrors errs -> String.concat Environment.NewLine errs
    | PersistenceError message -> message
