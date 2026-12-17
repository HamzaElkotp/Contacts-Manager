module Gui.ContactsGrid

open System
open System.Drawing
open System.Windows.Forms
open Domain
open StoreController
open Gui.Theme
open Gui.Controls

type GridContent =
    | ActiveContacts of tab: ContactTab * items: Contact array
    | TrashedContacts of items: TrashedContact array

type ContactsGridView = {
    Control: Control
    Render: GridContent -> int -> unit
    ApplyTheme: unit -> unit
}

let private applyGridColors
    (grid: DataGridView)
    (rowActionColumn: DataGridViewButtonColumn)
    (detailsColumn: DataGridViewButtonColumn)
    : unit =

    grid.BackgroundColor <- Colors.surface
    grid.GridColor <- Colors.border
    grid.ColumnHeadersDefaultCellStyle.BackColor <- Colors.headerSurface
    grid.ColumnHeadersDefaultCellStyle.ForeColor <- Colors.mutedText
    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor <- Colors.headerSurface
    grid.DefaultCellStyle.BackColor <- Colors.surface
    grid.DefaultCellStyle.ForeColor <- Colors.darkText
    grid.DefaultCellStyle.SelectionBackColor <- Colors.primaryTint
    grid.DefaultCellStyle.SelectionForeColor <- Colors.darkText
    grid.RowsDefaultCellStyle.BackColor <- Colors.surface
    grid.AlternatingRowsDefaultCellStyle.BackColor <- Colors.alternateRow
    rowActionColumn.DefaultCellStyle.ForeColor <- Colors.primary
    rowActionColumn.DefaultCellStyle.SelectionForeColor <- Colors.primary
    detailsColumn.DefaultCellStyle.ForeColor <- Colors.primary
    detailsColumn.DefaultCellStyle.SelectionForeColor <- Colors.primary
    grid.Invalidate()

let private styleGrid (grid: DataGridView) : unit =
    grid.Dock <- DockStyle.Fill
    grid.BorderStyle <- BorderStyle.None
    grid.CellBorderStyle <- DataGridViewCellBorderStyle.SingleHorizontal
    grid.ScrollBars <- ScrollBars.Vertical
    grid.RowHeadersVisible <- false
    grid.AllowUserToAddRows <- false
    grid.AllowUserToDeleteRows <- false
    grid.AllowUserToResizeRows <- false
    grid.ReadOnly <- true
    grid.MultiSelect <- false
    grid.SelectionMode <- DataGridViewSelectionMode.FullRowSelect
    grid.AutoSizeColumnsMode <- DataGridViewAutoSizeColumnsMode.Fill
    grid.ColumnHeadersHeight <- 48
    grid.RowTemplate.Height <- 54
    grid.EnableHeadersVisualStyles <- false
    grid.ColumnHeadersBorderStyle <- DataGridViewHeaderBorderStyle.None
    grid.ColumnHeadersDefaultCellStyle.Font <- Fonts.boldSmall
    grid.DefaultCellStyle.Font <- Fonts.small
    grid.DefaultCellStyle.Padding <- Padding(8, 0, 8, 0)

let private formatDaysRemaining (now: DateTimeOffset) (trashed: TrashedContact) : string =
    match Persistence.daysRemainingInTrash now trashed with
    | 0 -> "Expires today"
    | 1 -> "1 day left"
    | days -> sprintf "%d days left" days

let create (onSelect: string -> unit) (onRowAction: string -> unit) : ContactsGridView =
    let root = new TableLayoutPanel()
    root.Dock <- DockStyle.Fill
    root.ColumnCount <- 1
    root.RowCount <- 2
    root.BackColor <- Colors.background
    root.RowStyles.Add(RowStyle(SizeType.Percent, 100.0F)) |> ignore
    root.RowStyles.Add(RowStyle(SizeType.Absolute, 32.0F)) |> ignore

    let surfacePanel = makeCard Padding.Empty
    surfacePanel.Dock <- DockStyle.Fill
    surfacePanel.Margin <- Padding(0, 0, 0, 8)
    root.Controls.Add(surfacePanel, 0, 0)

    let grid = new DataGridView()
    styleGrid grid
    grid.Columns.Add("ContactName", "Contact Name") |> ignore
    grid.Columns.Add("PhoneNumber", "Phone Number") |> ignore
    grid.Columns.Add("EmailAddress", "Email Address") |> ignore
    let detailColumn = new DataGridViewTextBoxColumn()
    detailColumn.Name <- "Detail"
    detailColumn.HeaderText <- "Physical Address"
    grid.Columns.Add(detailColumn) |> ignore

    let rowActionColumn = new DataGridViewButtonColumn()
    rowActionColumn.Name <- "RowAction"
    rowActionColumn.HeaderText <- "Favorite"
    rowActionColumn.UseColumnTextForButtonValue <- false
    rowActionColumn.FlatStyle <- FlatStyle.Flat
    rowActionColumn.DefaultCellStyle.Alignment <- DataGridViewContentAlignment.MiddleCenter
    rowActionColumn.FillWeight <- 65.0F
    grid.Columns.Add(rowActionColumn) |> ignore

    let detailsColumn = new DataGridViewButtonColumn()
    detailsColumn.Name <- "Action"
    detailsColumn.HeaderText <- "Action"
    detailsColumn.Text <- "View Details"
    detailsColumn.UseColumnTextForButtonValue <- true
    detailsColumn.FlatStyle <- FlatStyle.Flat
    detailsColumn.DefaultCellStyle.Alignment <- DataGridViewContentAlignment.MiddleCenter
    detailsColumn.FillWeight <- 70.0F
    grid.Columns.Add(detailsColumn) |> ignore
    applyGridColors grid rowActionColumn detailsColumn

    for column in grid.Columns do
        column.SortMode <- DataGridViewColumnSortMode.NotSortable

    let emptyOverlay = new Panel()
    emptyOverlay.Dock <- DockStyle.Fill
    emptyOverlay.BackColor <- Colors.surface
    emptyOverlay.Visible <- false

    let emptyTitle = makeLabel Fonts.heading Colors.darkText "No contacts yet"
    emptyTitle.AutoSize <- false
    emptyTitle.Size <- Size(560, 42)
    emptyTitle.TextAlign <- ContentAlignment.MiddleCenter
    emptyOverlay.Controls.Add(emptyTitle)

    let emptySubtitle = makeLabel Fonts.body Colors.mutedText ""
    emptySubtitle.AutoSize <- false
    emptySubtitle.Size <- Size(560, 32)
    emptySubtitle.TextAlign <- ContentAlignment.MiddleCenter
    emptyOverlay.Controls.Add(emptySubtitle)

    let centerEmptyMessage () =
        let cx = max 0 ((emptyOverlay.ClientSize.Width - emptyTitle.Width) / 2)
        let cy = max 0 ((emptyOverlay.ClientSize.Height - 76) / 2)
        emptyTitle.Location <- Point(cx, cy)
        emptySubtitle.Location <- Point(cx, cy + 44)

    emptyOverlay.Resize.Add(fun _ -> centerEmptyMessage ())

    surfacePanel.Controls.Add(grid)
    surfacePanel.Controls.Add(emptyOverlay)

    let summaryLabel = makeLabel Fonts.small Colors.mutedText "Showing 0 of 0 contacts"
    summaryLabel.Dock <- DockStyle.Fill
    summaryLabel.TextAlign <- ContentAlignment.MiddleLeft
    root.Controls.Add(summaryLabel, 0, 1)

    let tryRowId (rowIndex: int) : string option =
        if rowIndex >= 0 && rowIndex < grid.Rows.Count then
            match grid.Rows.[rowIndex].Tag with
            | :? string as contactId -> Some contactId
            | _ -> None
        else
            None

    grid.CellContentClick.Add(fun e ->
        match tryRowId e.RowIndex with
        | Some contactId when e.ColumnIndex = detailsColumn.Index -> onSelect contactId
        | Some contactId when e.ColumnIndex = rowActionColumn.Index -> onRowAction contactId
        | _ -> ())

    grid.CellDoubleClick.Add(fun e ->
        if e.ColumnIndex <> detailsColumn.Index && e.ColumnIndex <> rowActionColumn.Index then
            tryRowId e.RowIndex |> Option.iter onSelect)

    let copyCell (columnIndex: int) =
        if grid.SelectedRows.Count > 0 then
            let cellText =
                match grid.SelectedRows.[0].Cells.[columnIndex].Value with
                | :? string as text -> text
                | _ -> ""
            if not (String.IsNullOrWhiteSpace cellText) && cellText <> "—" then
                Clipboard.SetText(cellText)

    let contextMenu = new ContextMenuStrip()
    let copyPhoneItem = new ToolStripMenuItem("Copy Phone Number")
    let copyEmailItem = new ToolStripMenuItem("Copy Email Address")
    copyPhoneItem.Click.Add(fun _ -> copyCell 1)
    copyEmailItem.Click.Add(fun _ -> copyCell 2)
    contextMenu.Items.Add(copyPhoneItem) |> ignore
    contextMenu.Items.Add(copyEmailItem) |> ignore
    grid.ContextMenuStrip <- contextMenu
    grid.Disposed.Add(fun _ -> contextMenu.Dispose())

    grid.CellMouseDown.Add(fun e ->
        if e.Button = MouseButtons.Right && e.RowIndex >= 0 then
            grid.ClearSelection()
            grid.Rows.[e.RowIndex].Selected <- true
            let emailVal =
                match grid.Rows.[e.RowIndex].Cells.[2].Value with
                | :? string as text -> text
                | _ -> ""
            copyEmailItem.Enabled <- (not (String.IsNullOrWhiteSpace emailVal) && emailVal <> "—"))

    grid.KeyDown.Add(fun e ->
        if e.Control && e.KeyCode = Keys.C then
            copyCell 1
            e.Handled <- true)

    let render (content: GridContent) (tabTotal: int) =
        let now = DateTimeOffset.UtcNow
        let shown =
            match content with
            | ActiveContacts (_, items) -> items.Length
            | TrashedContacts items -> items.Length

        grid.SuspendLayout()
        try
            grid.Rows.Clear()
            match content with
            | ActiveContacts (tab, items) ->
                detailColumn.HeaderText <- "Physical Address"
                rowActionColumn.HeaderText <- "Favorite"
                for contact in items do
                    let emailText = displayOptional "—" contact.Email
                    let addressText = displayOptional "—" contact.PhysicalAddress
                    let actionLabel =
                        match tab with
                        | FavoritesTab -> "Unfavorite"
                        | AllTab | TrashTab -> if contact.IsFavorite then "★ Favorite" else "☆ Favorite"

                    let rowIndex =
                        grid.Rows.Add(contact.Name, contact.PhoneNumber, emailText, addressText, actionLabel, "View Details")
                    grid.Rows.[rowIndex].Tag <- contact.Id
            | TrashedContacts items ->
                detailColumn.HeaderText <- "Retention"
                rowActionColumn.HeaderText <- "Restore"
                for trashed in items do
                    let c = trashed.Contact
                    let emailText = displayOptional "—" c.Email
                    let retentionText = formatDaysRemaining now trashed
                    let rowIndex =
                        grid.Rows.Add(c.Name, c.PhoneNumber, emailText, retentionText, "Restore", "View Details")
                    grid.Rows.[rowIndex].Tag <- c.Id

            grid.ClearSelection()
        finally
            grid.ResumeLayout()

        let noun = if tabTotal = 1 then "contact" else "contacts"
        summaryLabel.Text <- sprintf "Showing %d of %d %s" shown tabTotal noun

        if shown = 0 then
            if tabTotal = 0 then
                match content with
                | ActiveContacts (AllTab, _) ->
                    emptyTitle.Text <- "No contacts yet"
                    emptySubtitle.Text <- "Click \"+  Add New Contact\" to add your first contact."
                | ActiveContacts (FavoritesTab, _) ->
                    emptyTitle.Text <- "No favorite contacts yet"
                    emptySubtitle.Text <- "Click \"☆ Favorite\" on a contact to add it to Favorites."
                | ActiveContacts (TrashTab, _)
                | TrashedContacts _ ->
                    emptyTitle.Text <- "Trash is empty"
                    emptySubtitle.Text <- "Deleted contacts remain here for 30 days."
            else
                emptyTitle.Text <- "No matching contacts"
                emptySubtitle.Text <- "Try searching with a different name, phone, or email."
            centerEmptyMessage ()
            grid.Visible <- false
            emptyOverlay.Visible <- true
        else
            emptyOverlay.Visible <- false
            grid.Visible <- true

    let applyTheme () =
        root.BackColor <- Colors.background
        applyCardStyle surfacePanel
        applyGridColors grid rowActionColumn detailsColumn
        emptyOverlay.BackColor <- Colors.surface
        emptyTitle.ForeColor <- Colors.darkText
        emptySubtitle.ForeColor <- Colors.mutedText
        summaryLabel.ForeColor <- Colors.mutedText

    { Control = root
      Render = render
      ApplyTheme = applyTheme }
