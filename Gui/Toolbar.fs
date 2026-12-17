module Gui.Toolbar

open System.Drawing
open System.Windows.Forms
open Domain
open Gui.Theme
open Gui.Controls

type ToolbarView = {
    Control: Control
    ResetSearch: unit -> unit
    ApplyTheme: unit -> unit
}

let private sortOptions : (string * SortOrder) array =
    [| "Order Added", Default
       "Newest First", NewestFirst
       "Name (A–Z)", NameAsc
       "Name (Z–A)", NameDesc |]

let create
    (onQueryChange: SearchQuery -> unit)
    (onSortChange: SortOrder -> unit)
    (onAddClick: unit -> unit)
    : ToolbarView =

    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.Margin <- Padding(0, 0, 0, 12)

    let searchLabel = makeLabel Fonts.boldSmall Colors.darkText "Search contacts"
    searchLabel.Location <- Point(0, 0)
    panel.Controls.Add(searchLabel)

    let searchBox = makeTextBox "Search contacts..." "" 260 34 false
    searchBox.Location <- Point(0, 27)
    searchBox.Anchor <- AnchorStyles.Left ||| AnchorStyles.Top
    panel.Controls.Add(searchBox)

    let searchByLabel = makeLabel Fonts.body Colors.mutedText "Search by:"
    searchByLabel.Location <- Point(278, 34)
    panel.Controls.Add(searchByLabel)

    let makeRadio (text: string) (x: int) (isChecked: bool) =
        let radio = new RadioButton()
        radio.Text <- text
        radio.Checked <- isChecked
        radio.AutoSize <- true
        radio.Location <- Point(x, 32)
        radio.ForeColor <- Colors.darkText
        panel.Controls.Add(radio)
        radio

    let nameOption = makeRadio "Name" 354 true
    let phoneOption = makeRadio "Phone" 422 false
    let emailOption = makeRadio "Email" 494 false

    let sortLabel = makeLabel Fonts.body Colors.mutedText "Sort:"
    sortLabel.Location <- Point(566, 34)
    panel.Controls.Add(sortLabel)

    let sortCombo = new ComboBox()
    sortCombo.DropDownStyle <- ComboBoxStyle.DropDownList
    sortCombo.FlatStyle <- FlatStyle.Flat
    sortCombo.Font <- Fonts.small
    sortCombo.Location <- Point(606, 28)
    sortCombo.Size <- Size(140, 32)
    sortCombo.BackColor <- Colors.inputSurface
    sortCombo.ForeColor <- Colors.darkText
    for label, _ in sortOptions do
        sortCombo.Items.Add(label) |> ignore
    sortCombo.SelectedIndex <- 0
    panel.Controls.Add(sortCombo)

    let addButton = makeButton Primary "+  Add New Contact" (Size(168, 40))
    addButton.Top <- 24
    panel.Controls.Add(addButton)
    pinRight panel addButton

    let mutable suppressingEvents = false

    let currentQuery () : SearchQuery =
        let text = searchBox.Text.Trim()
        if text = "" then All
        elif phoneOption.Checked then ByPhone text
        elif emailOption.Checked then ByEmail text
        else ByName text

    let emitQuery () =
        if not suppressingEvents then
            onQueryChange (currentQuery ())

    searchBox.TextChanged.Add(fun _ -> emitQuery ())
    for radio in [ nameOption; phoneOption; emailOption ] do
        radio.CheckedChanged.Add(fun _ -> if radio.Checked then emitQuery ())

    sortCombo.SelectedIndexChanged.Add(fun _ ->
        if not suppressingEvents && sortCombo.SelectedIndex >= 0 && sortCombo.SelectedIndex < sortOptions.Length then
            onSortChange (snd sortOptions.[sortCombo.SelectedIndex]))

    addButton.Click.Add(fun _ -> onAddClick ())

    let resetSearch () =
        suppressingEvents <- true
        try
            searchBox.Clear()
            nameOption.Checked <- true
        finally
            suppressingEvents <- false

    let applyTheme () =
        panel.BackColor <- Colors.background
        searchLabel.ForeColor <- Colors.darkText
        applyTextBoxStyle searchBox
        searchByLabel.ForeColor <- Colors.mutedText
        nameOption.ForeColor <- Colors.darkText
        phoneOption.ForeColor <- Colors.darkText
        emailOption.ForeColor <- Colors.darkText
        sortLabel.ForeColor <- Colors.mutedText
        sortCombo.BackColor <- Colors.inputSurface
        sortCombo.ForeColor <- Colors.darkText
        applyButtonStyle Primary addButton

    { Control = panel
      ResetSearch = resetSearch
      ApplyTheme = applyTheme }
