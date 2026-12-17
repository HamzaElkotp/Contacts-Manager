module Gui.MainWindow

open System
open System.Drawing
open System.Windows.Forms
open Microsoft.Win32
open Domain
open App.ContactService
open Gui.Theme
open Gui.Controls

let private toFormErrors (err: StoreError) : string list =
    match err with
    | ValidationErrors errs -> errs
    | other -> [ formatError other ]

let create (initialState: AppState) : Form =
    let form = new Form()
    form.Text <- "Contact Manager"
    form.ClientSize <- Size(1200, 780)
    form.MinimumSize <- Size(1040, 680)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- Colors.background
    form.Font <- Fonts.body
    applyWindowTheme form

    let page = new TableLayoutPanel()
    page.Dock <- DockStyle.Fill
    page.Padding <- Padding(26, 24, 26, 16)
    page.ColumnCount <- 1
    page.RowCount <- 4
    page.BackColor <- Colors.background
    page.RowStyles.Add(RowStyle(SizeType.Absolute, 96.0F)) |> ignore
    page.RowStyles.Add(RowStyle(SizeType.Absolute, 48.0F)) |> ignore
    page.RowStyles.Add(RowStyle(SizeType.Absolute, 88.0F)) |> ignore
    page.RowStyles.Add(RowStyle(SizeType.Percent, 100.0F)) |> ignore
    form.Controls.Add(page)

    let mutable currentState = initialState
    let mutable render = ignore
    let mutable resetSearch = ignore
    let mutable applyThemeAll = ignore

    let applyMsg (msg: Msg) : Result<AppState, StoreError> =
        match dispatch msg currentState with
        | Ok nextState ->
            currentState <- nextState
            render ()
            Ok nextState
        | Error err -> Error err

    let submitForForm (msg: Msg) : Result<AppState, string list> =
        applyMsg msg |> Result.mapError toFormErrors

    let showError (title: string) (message: string) =
        MessageBox.Show(form, message, title, MessageBoxButtons.OK, MessageBoxIcon.Error) |> ignore

    let showInfo (title: string) (message: string) (icon: MessageBoxIcon) =
        MessageBox.Show(form, message, title, MessageBoxButtons.OK, icon) |> ignore

    let toggleFavoriteWithConfirm (owner: IWin32Window) (contact: Contact) : Result<Contact, string> =
        let confirmed =
            if contact.IsFavorite then
                confirmAction owner "Unfavorite Contact" (sprintf "Remove %s from favorites?" contact.Name)
            else
                true

        if not confirmed then
            Error ""
        else
            match applyMsg (ToggleFavorite contact.Id) with
            | Error err -> Error (formatError err)
            | Ok nextState ->
                match tryFindById contact.Id nextState with
                | Some updated -> Ok updated
                | None -> Error (formatError (NotFound (Id contact.Id)))

    let restoreWithConfirm (owner: IWin32Window) (contact: Contact) : Result<unit, string> =
        if not (confirmAction owner "Restore Contact" (sprintf "Restore %s from Trash?" contact.Name)) then
            Error ""
        else
            match applyMsg (RestoreFromTrash contact.Id) with
            | Ok _ -> Ok ()
            | Error err -> Error (formatError err)

    let openAddDialog () =
        let created =
            ContactForm.showDialog form None (fun data ->
                submitForForm (AddContact data))

        if created.IsSome then
            resetSearch ()

    let openEditDialog (owner: IWin32Window) (contact: Contact) : Contact option =
        ContactForm.showDialog owner (Some (toContactData contact)) (fun data ->
            submitForForm (UpdateContact (contact.Id, data))
            |> Result.bind (fun nextState ->
                match tryFindById contact.Id nextState with
                | Some updated -> Ok updated
                | None -> Error [ formatError (NotFound (Id contact.Id)) ]))

    let openDetailsDialog (contactId: string) =
        match currentState.ActiveTab with
        | TrashTab ->
            match tryFindTrashedById contactId currentState with
            | Some trashed -> ContactDetails.showTrashedDialog form trashed restoreWithConfirm
            | None -> ()
        | AllTab | FavoritesTab ->
            match tryFindById contactId currentState with
            | Some contact ->
                let handleDelete (target: Contact) =
                    applyMsg (DeleteContact target.Id)
                    |> Result.map ignore
                    |> Result.mapError formatError

                ContactDetails.showDialog form contact openEditDialog toggleFavoriteWithConfirm handleDelete
            | None -> ()

    let handleGridRowAction (contactId: string) =
        match currentState.ActiveTab with
        | TrashTab ->
            match tryFindTrashedById contactId currentState with
            | Some trashed ->
                match restoreWithConfirm form trashed.Contact with
                | Ok () -> ()
                | Error msg when msg <> "" -> showError "Restore Error" msg
                | Error _ -> ()
            | None -> ()
        | AllTab | FavoritesTab ->
            match tryFindById contactId currentState with
            | Some contact ->
                match toggleFavoriteWithConfirm form contact with
                | Ok _ -> ()
                | Error msg when msg <> "" -> showError "Favorite Error" msg
                | Error _ -> ()
            | None -> ()

    let handleUnfavoriteAll () =
        if confirmAction form "Unfavorite All Contacts" "Are you sure you want to remove all contacts from favorites?" then
            match applyMsg UnfavoriteAll with
            | Ok _ -> ()
            | Error err -> showError "Favorite Error" (formatError err)

    let handleDeleteAllOrEmpty () =
        let prompt =
            match currentState.ActiveTab with
            | AllTab when totalCount currentState > 0 ->
                Some ("Delete All Contacts", sprintf "Move all %d contact(s) to Trash? They stay there for 30 days." (totalCount currentState), DeleteAllInTab)
            | FavoritesTab when favoriteCount currentState > 0 ->
                Some ("Delete All Favorites", sprintf "Move all %d favorite contact(s) to Trash? They stay there for 30 days." (favoriteCount currentState), DeleteAllInTab)
            | TrashTab when trashCount currentState > 0 ->
                Some ("Empty Trash", sprintf "Permanently delete all %d contact(s) in Trash?" (trashCount currentState), EmptyTrash)
            | _ -> None

        match prompt with
        | Some (title, message, msg) when confirmAction form title message ->
            match applyMsg msg with
            | Ok _ -> ()
            | Error err -> showError title (formatError err)
        | _ -> ()

    let handleImport () =
        if currentState.ActiveTab <> TrashTab then
            use dialog = new OpenFileDialog()
            dialog.Title <-
                if currentState.ActiveTab = FavoritesTab then "Import Contacts to Favorites (JSON)"
                else "Import Contacts (JSON)"
            dialog.Filter <- "JSON files (*.json)|*.json"

            if dialog.ShowDialog(form) = DialogResult.OK then
                match importFromFile dialog.FileName currentState with
                | Ok (nextState, summary) ->
                    currentState <- nextState
                    render ()
                    let icon =
                        if summary.SkippedCount > 0 then MessageBoxIcon.Warning
                        else MessageBoxIcon.Information
                    showInfo "Import Summary" (formatImportSummary summary) icon
                | Error err -> showError "Import Error" (formatError err)

    let handleExport () =
        if tabCount currentState > 0 then
            let title, defaultName =
                match currentState.ActiveTab with
                | AllTab -> "Export All Contacts", "contacts"
                | FavoritesTab -> "Export Favorite Contacts", "favorite-contacts"
                | TrashTab -> "Export Trashed Contacts", "trashed-contacts"

            use dialog = new SaveFileDialog()
            dialog.Title <- title
            dialog.Filter <- "JSON files (*.json)|*.json|CSV files (*.csv)|*.csv"
            dialog.DefaultExt <- "json"
            dialog.AddExtension <- true
            dialog.FileName <- defaultName

            if dialog.ShowDialog(form) = DialogResult.OK then
                match exportActiveTab dialog.FileName currentState with
                | Ok count ->
                    showInfo "Export Complete" (sprintf "Exported %d contact(s) to:\n%s" count dialog.FileName) MessageBoxIcon.Information
                | Error err -> showError "Export Error" (formatError err)

    let toggleTheme () =
        setMode (nextMode (currentMode ()))
        saveCurrentMode ()
        applyThemeAll ()

    let header = Header.create toggleTheme
    let tabBar =
        TabBar.create
            (fun tab -> applyMsg (SetTab tab) |> ignore)
            handleImport
            handleExport
            handleUnfavoriteAll
            handleDeleteAllOrEmpty
    let toolbar =
        Toolbar.create
            (fun query -> applyMsg (SetQuery query) |> ignore)
            (fun order -> applyMsg (SetSort order) |> ignore)
            openAddDialog
    let grid = ContactsGrid.create openDetailsDialog handleGridRowAction

    applyThemeAll <- fun () ->
        form.BackColor <- Colors.background
        page.BackColor <- Colors.background
        applyWindowTheme form
        header.ApplyTheme ()
        tabBar.ApplyTheme ()
        toolbar.ApplyTheme ()
        grid.ApplyTheme ()

    let onSystemPrefChanged =
        UserPreferenceChangedEventHandler(fun _ _ ->
            if currentMode () = System && not form.IsDisposed && form.IsHandleCreated then
                form.BeginInvoke(Action(fun () ->
                    refreshSystemPalette ()
                    applyThemeAll ()))
                |> ignore)

    SystemEvents.UserPreferenceChanged.AddHandler(onSystemPrefChanged)
    form.FormClosed.Add(fun _ -> SystemEvents.UserPreferenceChanged.RemoveHandler(onSystemPrefChanged))

    resetSearch <- toolbar.ResetSearch
    render <- fun () ->
        header.Render (totalCount currentState)
        tabBar.Render currentState.ActiveTab (totalCount currentState) (favoriteCount currentState) (trashCount currentState)
        let content =
            match currentState.ActiveTab with
            | TrashTab -> ContactsGrid.TrashedContacts (visibleTrash currentState)
            | tab -> ContactsGrid.ActiveContacts (tab, visibleContacts currentState)
        grid.Render content (tabCount currentState)

    page.Controls.Add(header.Control, 0, 0)
    page.Controls.Add(tabBar.Control, 0, 1)
    page.Controls.Add(toolbar.Control, 0, 2)
    page.Controls.Add(grid.Control, 0, 3)

    render ()
    form
