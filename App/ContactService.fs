module App.ContactService

open System
open System.IO
open Domain
open StoreController

type AppState = {
    Store: ContactStore
    ActiveTab: ContactTab
    Query: SearchQuery
    SortBy: SortOrder
    FilePath: string
}

type Msg =
    | SetTab of ContactTab
    | SetQuery of SearchQuery
    | SetSort of SortOrder
    | AddContact of ContactData
    | UpdateContact of id: string * ContactData
    | DeleteContact of id: string
    | ToggleFavorite of id: string
    | UnfavoriteAll

let defaultFilePath : string =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ContactsManager",
        "contacts.json")

let emptyState (filePath: string) : AppState =
    { Store = Persistence.emptyStore
      ActiveTab = AllTab
      Query = All
      SortBy = Default
      FilePath = filePath }

let loadState (filePath: string) : Result<AppState, StoreError> =
    Persistence.readFromFile filePath
    |> Result.map (fun store ->
        { Store = store
          ActiveTab = AllTab
          Query = All
          SortBy = Default
          FilePath = filePath })

/// Pure state transition; the boolean indicates whether the store changed and must be persisted.
let applyMsg (msg: Msg) (state: AppState) : Result<AppState * bool, StoreError> =
    match msg with
    | SetTab tab ->
        Ok ({ state with ActiveTab = tab }, false)
    | SetQuery query ->
        Ok ({ state with Query = query }, false)
    | SetSort order ->
        Ok ({ state with SortBy = order }, false)
    | AddContact data ->
        Store.addContact data state.Store
        |> Result.map (fun newStore ->
            { state with Store = newStore; ActiveTab = AllTab; Query = All }, true)
    | UpdateContact (id, data) ->
        Store.replaceContact (Id id) data state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, true)
    | DeleteContact id ->
        Store.deleteContact (Id id) state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, true)
    | ToggleFavorite id ->
        Store.toggleFavorite (Id id) state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, true)
    | UnfavoriteAll ->
        Ok ({ state with Store = Store.unfavoriteAll state.Store }, true)

let dispatch (msg: Msg) (state: AppState) : Result<AppState, StoreError> =
    match applyMsg msg state with
    | Error err -> Error err
    | Ok (nextState, false) -> Ok nextState
    | Ok (nextState, true) ->
        Persistence.writeToFile nextState.FilePath (FromArray nextState.Store.Items)
        |> Result.map (fun () -> nextState)

let tabContacts (state: AppState) : Contact array =
    match state.ActiveTab with
    | AllTab -> state.Store.Items
    | FavoritesTab -> state.Store.Items |> Array.filter (fun c -> c.IsFavorite)

let visibleContacts (state: AppState) : Contact array =
    tabContacts state
    |> Store.filterContacts state.Query
    |> Store.sortContacts state.SortBy

let totalCount (state: AppState) : int =
    state.Store.Items.Length

let tabCount (state: AppState) : int =
    (tabContacts state).Length

let favoriteCount (state: AppState) : int =
    state.Store.Items |> Array.sumBy (fun c -> if c.IsFavorite then 1 else 0)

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
