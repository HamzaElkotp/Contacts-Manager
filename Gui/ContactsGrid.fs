module Gui.ContactsGrid

open System.Drawing
open System.Windows.Forms
open Domain
open Gui.Theme
open Gui.Controls

type ContactsGridView = {
    Control: Control
    Render: Contact array -> int -> unit
    ApplyTheme: unit -> unit
}

let private applyGridColors (grid: DataGridView) (actionColumn: DataGridViewButtonColumn) : unit =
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
    actionColumn.DefaultCellStyle.ForeColor <- Colors.primary
    actionColumn.DefaultCellStyle.SelectionForeColor <- Colors.primary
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

let create (onSelect: string -> unit) : ContactsGridView =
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
    grid.Columns.Add("Address", "Physical Address") |> ignore

    let actionColumn = new DataGridViewButtonColumn()
    actionColumn.Name <- "Action"
    actionColumn.HeaderText <- "Action"
    actionColumn.Text <- "View Details"
    actionColumn.UseColumnTextForButtonValue <- true
    actionColumn.FlatStyle <- FlatStyle.Flat
    actionColumn.DefaultCellStyle.Alignment <- DataGridViewContentAlignment.MiddleCenter
    actionColumn.FillWeight <- 75.0F
    grid.Columns.Add(actionColumn) |> ignore
    applyGridColors grid actionColumn

    for column in grid.Columns do
        column.SortMode <- DataGridViewColumnSortMode.NotSortable

    let emptyOverlay = new Panel()
    emptyOverlay.Dock <- DockStyle.Fill
    emptyOverlay.BackColor <- Colors.surface
    emptyOverlay.Visible <- false

    let emptyTitle = makeLabel Fonts.heading Colors.darkText "No contacts yet"
    emptyTitle.AutoSize <- false
    emptyTitle.Size <- Size(540, 42)
    emptyTitle.TextAlign <- ContentAlignment.MiddleCenter
    emptyOverlay.Controls.Add(emptyTitle)

    let emptySubtitle = makeLabel Fonts.body Colors.mutedText ""
    emptySubtitle.AutoSize <- false
    emptySubtitle.Size <- Size(540, 32)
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

    let tryOpenRow (rowIndex: int) =
        if rowIndex >= 0 && rowIndex < grid.Rows.Count then
            match grid.Rows.[rowIndex].Tag with
            | :? string as contactId -> onSelect contactId
            | _ -> ()

    grid.CellContentClick.Add(fun e ->
        if e.ColumnIndex = actionColumn.Index then
            tryOpenRow e.RowIndex)

    grid.CellDoubleClick.Add(fun e ->
        if e.ColumnIndex <> actionColumn.Index then
            tryOpenRow e.RowIndex)

    let render (visibleContacts: Contact array) (totalCount: int) =
        grid.SuspendLayout()
        try
            grid.Rows.Clear()
            for contact in visibleContacts do
                let emailText = displayOptional "—" contact.Email
                let addressText = displayOptional "—" contact.PhysicalAddress
                let rowIndex =
                    grid.Rows.Add(contact.Name, contact.PhoneNumber, emailText, addressText, "View Details")
                grid.Rows.[rowIndex].Tag <- contact.Id
            grid.ClearSelection()
        finally
            grid.ResumeLayout()

        let shown = visibleContacts.Length
        let noun = if totalCount = 1 then "contact" else "contacts"
        summaryLabel.Text <- sprintf "Showing %d of %d %s" shown totalCount noun

        if shown = 0 then
            if totalCount = 0 then
                emptyTitle.Text <- "No contacts yet"
                emptySubtitle.Text <- "Click \"+  Add New Contact\" to add your first contact."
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
        applyGridColors grid actionColumn
        emptyOverlay.BackColor <- Colors.surface
        emptyTitle.ForeColor <- Colors.darkText
        emptySubtitle.ForeColor <- Colors.mutedText
        summaryLabel.ForeColor <- Colors.mutedText

    { Control = root
      Render = render
      ApplyTheme = applyTheme }
