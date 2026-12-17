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

let create (onQueryChange: SearchQuery -> unit) (onAddClick: unit -> unit) : ToolbarView =
    let panel = new Panel()
    panel.Dock <- DockStyle.Fill
    panel.Margin <- Padding(0, 0, 0, 12)

    let searchLabel = makeLabel Fonts.boldSmall Colors.darkText "Search contacts"
    searchLabel.Location <- Point(0, 0)
    panel.Controls.Add(searchLabel)

    let searchBox = makeTextBox "Search contacts..." "" 310 34 false
    searchBox.Location <- Point(0, 27)
    searchBox.Anchor <- AnchorStyles.Left ||| AnchorStyles.Top
    panel.Controls.Add(searchBox)

    let searchByLabel = makeLabel Fonts.body Colors.mutedText "Search by:"
    searchByLabel.Location <- Point(335, 34)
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

    let nameOption = makeRadio "Name" 416 true
    let phoneOption = makeRadio "Phone" 488 false

    let addButton = makeButton Primary "+  Add New Contact" (Size(174, 40))
    addButton.Top <- 24
    panel.Controls.Add(addButton)
    pinRight panel addButton

    let mutable suppressingEvents = false

    let currentQuery () : SearchQuery =
        let text = searchBox.Text.Trim()
        if text = "" then All
        elif phoneOption.Checked then ByPhone text
        else ByName text

    let emitQuery () =
        if not suppressingEvents then
            onQueryChange (currentQuery ())

    searchBox.TextChanged.Add(fun _ -> emitQuery ())
    nameOption.CheckedChanged.Add(fun _ -> if nameOption.Checked then emitQuery ())
    phoneOption.CheckedChanged.Add(fun _ -> if phoneOption.Checked then emitQuery ())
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
        applyButtonStyle Primary addButton

    { Control = panel
      ResetSearch = resetSearch
      ApplyTheme = applyTheme }
