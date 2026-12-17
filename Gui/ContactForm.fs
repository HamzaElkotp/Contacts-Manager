module Gui.ContactForm

open System
open System.Drawing
open System.Windows.Forms
open Domain
open Gui.Theme
open Gui.Controls

let private toOptionalInput (text: string) : string option =
    if String.IsNullOrWhiteSpace(text) then None
    else Some text

let showDialog<'T>
    (owner: IWin32Window)
    (initial: ContactData option)
    (onSubmit: ContactData -> Result<'T, string list>)
    : 'T option =

    let isEdit = initial.IsSome
    let titleText = if isEdit then "Edit Contact" else "Add New Contact"
    let subtitleText =
        if isEdit then "Update the contact details below."
        else "Enter the contact details below."
    let submitText = if isEdit then "Save Changes" else "Save Contact"

    use dialog = makeDialog titleText (Size(556, 620))

    let layout = new FlowLayoutPanel()
    layout.FlowDirection <- FlowDirection.TopDown
    layout.WrapContents <- false
    layout.AutoSize <- true
    layout.AutoSizeMode <- AutoSizeMode.GrowAndShrink
    layout.Padding <- Padding(32, 24, 32, 24)
    layout.BackColor <- Colors.background
    dialog.Controls.Add(layout)

    let fieldWidth = 492

    let titleLabel = makeLabel Fonts.heading Colors.darkText titleText
    titleLabel.Margin <- Padding(0, 0, 0, 4)
    layout.Controls.Add(titleLabel)

    let subtitleLabel = makeLabel Fonts.body Colors.mutedText subtitleText
    subtitleLabel.Margin <- Padding(0, 0, 0, 16)
    layout.Controls.Add(subtitleLabel)

    let errorBanner = new Panel()
    errorBanner.BackColor <- Colors.errorSurface
    errorBanner.AutoSize <- true
    errorBanner.AutoSizeMode <- AutoSizeMode.GrowAndShrink
    errorBanner.MinimumSize <- Size(fieldWidth, 0)
    errorBanner.MaximumSize <- Size(fieldWidth, 0)
    errorBanner.Padding <- Padding(12, 10, 12, 10)
    errorBanner.Margin <- Padding(0, 0, 0, 14)
    errorBanner.Visible <- false
    errorBanner.Paint.Add(fun e ->
        ControlPaint.DrawBorder(e.Graphics, errorBanner.ClientRectangle, Colors.errorBorder, ButtonBorderStyle.Solid))

    let errorLabel = makeLabel Fonts.small Colors.errorText ""
    errorLabel.Location <- Point(12, 10)
    errorLabel.MaximumSize <- Size(fieldWidth - 26, 0)
    errorBanner.Controls.Add(errorLabel)
    layout.Controls.Add(errorBanner)

    let addField (caption: string) (placeholder: string) (value: string) (height: int) (multiline: bool) =
        let label = makeLabel Fonts.boldSmall Colors.darkText caption
        label.Margin <- Padding(0, 0, 0, 6)
        layout.Controls.Add(label)

        let box = makeTextBox placeholder value fieldWidth height multiline
        box.Margin <- Padding(0, 0, 0, 14)
        layout.Controls.Add(box)
        box

    let seed =
        initial
        |> Option.defaultValue
            { Name = ""
              PhoneNumber = ""
              Email = None
              PhysicalAddress = None }

    let fullNameBox = addField "Full Name *" "Enter full name (2–20 characters)" seed.Name 34 false
    let phoneBox = addField "Phone Number *" "Enter phone number (7–15 digits)" seed.PhoneNumber 34 false
    let emailBox =
        addField
            "Email Address (optional)"
            "example@gmail.com or example@outlook.com"
            (seed.Email |> Option.defaultValue "")
            34
            false
    let addressBox =
        addField
            "Physical Address (optional)"
            "Enter physical address (up to 100 characters)"
            (seed.PhysicalAddress |> Option.defaultValue "")
            92
            true

    let buttonRow = new Panel()
    buttonRow.Size <- Size(fieldWidth, 44)
    buttonRow.Margin <- Padding(0, 8, 0, 0)
    layout.Controls.Add(buttonRow)

    let cancelButton = makeButton Secondary "Cancel" (Size(112, 40))
    cancelButton.Location <- Point(fieldWidth - 112, 2)
    buttonRow.Controls.Add(cancelButton)

    let saveButton = makeButton Primary submitText (Size(148, 40))
    saveButton.Location <- Point(fieldWidth - 112 - 10 - 148, 2)
    buttonRow.Controls.Add(saveButton)

    let fitDialog () =
        layout.PerformLayout()
        dialog.ClientSize <- Size(fieldWidth + 64, layout.PreferredSize.Height)

    fitDialog ()

    let mutable outcome: 'T option = None

    saveButton.Click.Add(fun _ ->
        let data: ContactData =
            { Name = fullNameBox.Text
              PhoneNumber = phoneBox.Text
              Email = toOptionalInput emailBox.Text
              PhysicalAddress = toOptionalInput addressBox.Text }

        match onSubmit data with
        | Ok result ->
            outcome <- Some result
            dialog.Close()
        | Error errors ->
            errorLabel.Text <-
                errors
                |> List.map (fun msg -> "• " + msg)
                |> String.concat Environment.NewLine
            errorBanner.Visible <- true
            fitDialog ())

    cancelButton.Click.Add(fun _ -> dialog.Close())
    dialog.AcceptButton <- saveButton
    dialog.CancelButton <- cancelButton
    dialog.ShowDialog(owner) |> ignore
    outcome
