module Gui.Controls

open System
open System.Drawing
open System.Drawing.Drawing2D
open System.Windows.Forms
open Gui.Theme

type ButtonKind =
    | Primary
    | Secondary
    | Danger

let applyButtonStyle (kind: ButtonKind) (button: Button) : unit =
    match kind with
    | Primary ->
        button.BackColor <- Colors.primary
        button.ForeColor <- Color.White
        button.FlatAppearance.BorderSize <- 0
    | Secondary ->
        button.BackColor <- Colors.surface
        button.ForeColor <- Colors.darkText
        button.FlatAppearance.BorderColor <- Colors.border
        button.FlatAppearance.BorderSize <- 1
    | Danger ->
        button.BackColor <- Colors.danger
        button.ForeColor <- Color.White
        button.FlatAppearance.BorderSize <- 0

let makeButton (kind: ButtonKind) (text: string) (size: Size) : Button =
    let button = new Button()
    button.Text <- text
    button.Size <- size
    button.FlatStyle <- FlatStyle.Flat
    button.Font <- Fonts.boldSmall
    button.Cursor <- Cursors.Hand
    applyButtonStyle kind button
    button

let makeLabel (font: Font) (color: Color) (text: string) : Label =
    let label = new Label()
    label.Text <- text
    label.Font <- font
    label.ForeColor <- color
    label.AutoSize <- true
    label

let makeCaption (text: string) : Label =
    makeLabel Fonts.caption Colors.mutedText (text.ToUpperInvariant())

let applyTextBoxStyle (box: TextBox) : unit =
    box.BackColor <- Colors.inputSurface
    box.ForeColor <- Colors.darkText
    box.BorderStyle <- BorderStyle.FixedSingle

let makeTextBox (placeholder: string) (initialValue: string) (width: int) (height: int) (multiline: bool) : TextBox =
    let box = new TextBox()
    box.Font <- Fonts.body
    box.Size <- Size(width, height)
    box.PlaceholderText <- placeholder
    box.Text <- initialValue
    box.Multiline <- multiline
    applyTextBoxStyle box
    if multiline then
        box.ScrollBars <- ScrollBars.Vertical
    box

let applyCardStyle (panel: Panel) : unit =
    panel.BackColor <- Colors.surface

let makeCard (padding: Padding) : Panel =
    let panel = new Panel()
    applyCardStyle panel
    panel.BorderStyle <- BorderStyle.FixedSingle
    panel.Padding <- padding
    panel

let makeDialog (title: string) (clientSize: Size) : Form =
    let dialog = new Form()
    dialog.Text <- title
    dialog.ClientSize <- clientSize
    dialog.FormBorderStyle <- FormBorderStyle.FixedDialog
    dialog.MaximizeBox <- false
    dialog.MinimizeBox <- false
    dialog.StartPosition <- FormStartPosition.CenterParent
    dialog.BackColor <- Colors.background
    dialog.Font <- Fonts.body
    applyWindowTheme dialog
    dialog

let confirmAction (owner: IWin32Window) (title: string) (message: string) : bool =
    MessageBox.Show(
        owner,
        message,
        title,
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning) = DialogResult.Yes

let contactInitials (name: string) : string =
    let trimmed = if isNull name then "" else name.Trim()
    let parts = trimmed.Split([| ' ' |], StringSplitOptions.RemoveEmptyEntries)
    match parts with
    | [||] -> "?"
    | [| single |] when single.Length >= 2 -> single.Substring(0, 2).ToUpperInvariant()
    | [| single |] -> single.ToUpperInvariant()
    | many -> sprintf "%c%c" (Char.ToUpperInvariant many.[0].[0]) (Char.ToUpperInvariant many.[many.Length - 1].[0])

let makeAvatar (diameter: int) (name: string) : Label =
    let avatar = new Label()
    avatar.Text <- contactInitials name
    avatar.Size <- Size(diameter, diameter)
    avatar.BackColor <- Colors.primarySoft
    avatar.ForeColor <- Colors.primary
    avatar.Font <- Fonts.avatar
    avatar.TextAlign <- ContentAlignment.MiddleCenter

    use path = new GraphicsPath()
    path.AddEllipse(0, 0, diameter, diameter)
    avatar.Region <- new Region(path)
    avatar

let makeDetailRow (caption: string) (value: string) (width: int) (valueHeight: int) : Panel * Label =
    let container = new Panel()
    container.Size <- Size(width, valueHeight + 24)
    container.Margin <- Padding(0, 0, 0, 10)

    let captionLabel = makeCaption caption
    captionLabel.Location <- Point(0, 0)
    container.Controls.Add(captionLabel)

    let valueLabel = new Label()
    valueLabel.Text <- value
    valueLabel.Font <- Fonts.detailValue
    valueLabel.ForeColor <- Colors.darkText
    valueLabel.Location <- Point(0, 20)
    valueLabel.Size <- Size(width, valueHeight)
    valueLabel.AutoEllipsis <- true
    container.Controls.Add(valueLabel)

    container, valueLabel

let wireCopyButton (button: Button) (getText: unit -> string) : unit =
    let timer = new Timer()
    timer.Interval <- 1400
    timer.Tick.Add(fun _ ->
        timer.Stop()
        if not button.IsDisposed then
            button.Text <- "Copy")
    button.Disposed.Add(fun _ -> timer.Dispose())

    button.Click.Add(fun _ ->
        let text = getText ()
        if not (String.IsNullOrWhiteSpace text) then
            Clipboard.SetText(text)
            button.Text <- "Copied!"
            timer.Stop()
            timer.Start())

let makeCopyableDetailRow (caption: string) (width: int) (valueHeight: int) : Panel * Label * Button =
    let copyWidth = 76
    let container, valueLabel = makeDetailRow caption "" (width - copyWidth - 10) valueHeight
    container.Size <- Size(width, container.Height)

    let copyButton = makeButton Secondary "Copy" (Size(copyWidth, 28))
    copyButton.Location <- Point(width - copyWidth, 16)
    container.Controls.Add(copyButton)

    container, valueLabel, copyButton

let pinRight (container: Control) (child: Control) : unit =
    let align () =
        child.Left <- max 0 (container.ClientSize.Width - child.Width)
    align ()
    container.Resize.Add(fun _ -> align ())

let displayOptional (fallback: string) (value: string option) : string =
    value
    |> Option.filter (fun s -> not (String.IsNullOrWhiteSpace s))
    |> Option.defaultValue fallback
