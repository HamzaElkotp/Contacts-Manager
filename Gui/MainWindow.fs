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
    form.MinimumSize <- Size(1000, 680)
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
        match tryFindById contactId currentState with
        | Some contact ->
            let handleDelete (target: Contact) =
                applyMsg (DeleteContact target.Id)
                |> Result.map ignore
                |> Result.mapError formatError

            ContactDetails.showDialog form contact openEditDialog toggleFavoriteWithConfirm handleDelete
        | None -> ()

    let handleGridFavorite (contactId: string) =
        match tryFindById contactId currentState with
        | Some contact ->
            match toggleFavoriteWithConfirm form contact with
            | Ok _ -> ()
            | Error msg when msg <> "" ->
                MessageBox.Show(form, msg, "Favorite Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                |> ignore
            | Error _ -> ()
        | None -> ()

    let handleUnfavoriteAll () =
        if confirmAction form "Unfavorite All Contacts" "Are you sure you want to remove all contacts from favorites?" then
            match applyMsg UnfavoriteAll with
            | Ok _ -> ()
            | Error err ->
                MessageBox.Show(form, formatError err, "Favorite Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                |> ignore

    let toggleTheme () =
        setMode (nextMode (currentMode ()))
        saveCurrentMode ()
        applyThemeAll ()

    let header = Header.create toggleTheme
    let tabBar = TabBar.create (fun tab -> applyMsg (SetTab tab) |> ignore) handleUnfavoriteAll
    let toolbar =
        Toolbar.create
            (fun query -> applyMsg (SetQuery query) |> ignore)
            (fun order -> applyMsg (SetSort order) |> ignore)
            openAddDialog
    let grid = ContactsGrid.create openDetailsDialog handleGridFavorite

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
        tabBar.Render currentState.ActiveTab (totalCount currentState) (favoriteCount currentState)
        grid.Render currentState.ActiveTab (visibleContacts currentState) (tabCount currentState)

    page.Controls.Add(header.Control, 0, 0)
    page.Controls.Add(tabBar.Control, 0, 1)
    page.Controls.Add(toolbar.Control, 0, 2)
    page.Controls.Add(grid.Control, 0, 3)

    render ()
    form
