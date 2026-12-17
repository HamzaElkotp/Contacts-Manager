module App.ContactService

open System
open System.IO
open Domain
open StoreController

type AppState = {
    Store: ContactStore
    Trash: TrashedContact array
    ActiveTab: ContactTab
    Query: SearchQuery
    SortBy: SortOrder
    FilePath: string
    TrashFilePath: string
}

type Msg =
    | SetTab of ContactTab
    | SetQuery of SearchQuery
    | SetSort of SortOrder
    | AddContact of ContactData
    | UpdateContact of id: string * ContactData
    | DeleteContact of id: string
    | DeleteAllInTab
    | ToggleFavorite of id: string
    | UnfavoriteAll
    | RestoreFromTrash of id: string
    | EmptyTrash

type private PersistFlags = {
    SaveContacts: bool
    SaveTrash: bool
}

let private noPersist = { SaveContacts = false; SaveTrash = false }
let private persistContactsOnly = { SaveContacts = true; SaveTrash = false }
let private persistBoth = { SaveContacts = true; SaveTrash = true }
let private persistTrashOnly = { SaveContacts = false; SaveTrash = true }

let defaultFilePath : string =
    Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "ContactsManager",
        "contacts.json")

let emptyState (filePath: string) : AppState =
    { Store = Persistence.emptyStore
      Trash = [||]
      ActiveTab = AllTab
      Query = All
      SortBy = Default
      FilePath = filePath
      TrashFilePath = Persistence.trashFilePathFor filePath }

let loadState (filePath: string) : Result<AppState, StoreError> =
    let trashPath = Persistence.trashFilePathFor filePath
    match Persistence.readFromFile filePath, Persistence.readTrashFromFile trashPath with
    | Error err, _ -> Error err
    | _, Error err -> Error err
    | Ok store, Ok rawTrash ->
        let retainedTrash, expiredAny = Persistence.purgeExpiredTrash DateTimeOffset.UtcNow rawTrash
        let persistResult =
            if expiredAny then Persistence.writeTrashToFile trashPath retainedTrash
            else Ok ()

        persistResult
        |> Result.map (fun () ->
            { Store = store
              Trash = retainedTrash
              ActiveTab = AllTab
              Query = All
              SortBy = Default
              FilePath = filePath
              TrashFilePath = trashPath })

let tabContacts (state: AppState) : Contact array =
    match state.ActiveTab with
    | AllTab -> state.Store.Items
    | FavoritesTab -> state.Store.Items |> Array.filter (fun c -> c.IsFavorite)
    | TrashTab -> state.Trash |> Array.map (fun t -> t.Contact)

/// Pure state transition; returns flags showing which files must be persisted.
let private applyMsgWithFlags (now: DateTimeOffset) (msg: Msg) (state: AppState) : Result<AppState * PersistFlags, StoreError> =
    match msg with
    | SetTab tab ->
        Ok ({ state with ActiveTab = tab }, noPersist)
    | SetQuery query ->
        Ok ({ state with Query = query }, noPersist)
    | SetSort order ->
        Ok ({ state with SortBy = order }, noPersist)
    | AddContact data ->
        Store.addContact data state.Store
        |> Result.map (fun newStore ->
            { state with Store = newStore; ActiveTab = AllTab; Query = All }, persistContactsOnly)
    | UpdateContact (id, data) ->
        Store.replaceContact (Id id) data state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, persistContactsOnly)
    | DeleteContact id ->
        match Store.findContact (Id id) state.Store with
        | Error err -> Error err
        | Ok target ->
            Store.deleteContact (Id id) state.Store
            |> Result.map (fun newStore ->
                let trashed = { Contact = target; DeletedAt = now }
                { state with Store = newStore; Trash = Array.append [| trashed |] state.Trash }, persistBoth)
    | DeleteAllInTab ->
        let targets =
            match state.ActiveTab with
            | AllTab -> state.Store.Items
            | FavoritesTab -> state.Store.Items |> Array.filter (fun c -> c.IsFavorite)
            | TrashTab -> [||]

        if targets.Length = 0 then
            Ok (state, noPersist)
        else
            let ids = targets |> Array.map (fun c -> c.Id) |> Set.ofArray
            let newStore = Store.deleteContactsByIds ids state.Store
            let newlyTrashed = targets |> Array.map (fun c -> { Contact = c; DeletedAt = now })
            Ok ({ state with Store = newStore; Trash = Array.append newlyTrashed state.Trash }, persistBoth)
    | ToggleFavorite id ->
        Store.toggleFavorite (Id id) state.Store
        |> Result.map (fun newStore -> { state with Store = newStore }, persistContactsOnly)
    | UnfavoriteAll ->
        Ok ({ state with Store = Store.unfavoriteAll state.Store }, persistContactsOnly)
    | RestoreFromTrash id ->
        match state.Trash |> Array.tryFind (fun item -> item.Contact.Id = id) with
        | None -> Error (NotFound (Id id))
        | Some item ->
            Store.restoreContact item.Contact state.Store
            |> Result.map (fun newStore ->
                let remainingTrash = state.Trash |> Array.filter (fun t -> t.Contact.Id <> id)
                { state with Store = newStore; Trash = remainingTrash }, persistBoth)
    | EmptyTrash ->
        if state.Trash.Length = 0 then Ok (state, noPersist)
        else Ok ({ state with Trash = [||] }, persistTrashOnly)

let dispatch (msg: Msg) (state: AppState) : Result<AppState, StoreError> =
    match applyMsgWithFlags DateTimeOffset.UtcNow msg state with
    | Error err -> Error err
    | Ok (nextState, flags) ->
        let saveContacts () =
            if flags.SaveContacts then Persistence.writeToFile nextState.FilePath (FromArray nextState.Store.Items)
            else Ok ()
        let saveTrash () =
            if flags.SaveTrash then Persistence.writeTrashToFile nextState.TrashFilePath nextState.Trash
            else Ok ()

        saveContacts ()
        |> Result.bind saveTrash
        |> Result.map (fun () -> nextState)

let visibleContacts (state: AppState) : Contact array =
    tabContacts state
    |> Store.filterContacts state.Query
    |> Store.sortContacts state.SortBy

let visibleTrash (state: AppState) : TrashedContact array =
    let orderedContacts = visibleContacts { state with ActiveTab = TrashTab }
    let byId = state.Trash |> Array.map (fun item -> item.Contact.Id, item) |> Map.ofArray
    orderedContacts |> Array.choose (fun c -> Map.tryFind c.Id byId)

let totalCount (state: AppState) : int =
    state.Store.Items.Length

let tabCount (state: AppState) : int =
    (tabContacts state).Length

let favoriteCount (state: AppState) : int =
    state.Store.Items |> Array.sumBy (fun c -> if c.IsFavorite then 1 else 0)

let trashCount (state: AppState) : int =
    state.Trash.Length

let tryFindById (id: string) (state: AppState) : Contact option =
    Map.tryFind id state.Store.ById

let tryFindTrashedById (id: string) (state: AppState) : TrashedContact option =
    state.Trash |> Array.tryFind (fun item -> item.Contact.Id = id)

let toContactData (contact: Contact) : ContactData =
    { Name = contact.Name
      PhoneNumber = contact.PhoneNumber
      Email = contact.Email
      PhysicalAddress = contact.PhysicalAddress }

let exportActiveTab (targetPath: string) (state: AppState) : Result<int, StoreError> =
    let items = tabContacts state
    Persistence.exportContactsToFile targetPath items
    |> Result.map (fun () -> items.Length)

let importFromFile (sourcePath: string) (state: AppState) : Result<AppState * ImportSummary, StoreError> =
    match Persistence.readImportFile sourcePath with
    | Error err -> Error err
    | Ok entries ->
        let forceFavorite = (state.ActiveTab = FavoritesTab)
        let nextStore, summary = Store.importContacts forceFavorite entries state.Store
        let nextState = { state with Store = nextStore }
        if summary.ImportedCount > 0 then
            Persistence.writeToFile nextState.FilePath (FromArray nextState.Store.Items)
            |> Result.map (fun () -> nextState, summary)
        else
            Ok (nextState, summary)

let formatImportSummary (summary: ImportSummary) : string =
    let header = sprintf "Imported %d contact(s). Skipped %d contact(s)." summary.ImportedCount summary.SkippedCount
    match summary.Errors with
    | [] -> header
    | errs ->
        let shown = errs |> List.truncate 8
        let extra =
            if errs.Length > 8 then [ sprintf "...and %d more." (errs.Length - 8) ]
            else []
        String.concat Environment.NewLine ([ header; "" ] @ shown @ extra)

let formatError (err: StoreError) : string =
    match err with
    | NotFound (Id id) -> sprintf "Contact (%s) was not found." id
    | NotFound (Phone phone) -> sprintf "No contact found with phone number %s." phone
    | ValidationErrors errs -> String.concat Environment.NewLine errs
    | PersistenceError message -> message
