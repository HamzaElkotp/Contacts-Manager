module Gui.ContactDetails

open System.Drawing
open System.Windows.Forms
open Domain
open Gui.Theme
open Gui.Controls

let showDialog
    (owner: IWin32Window)
    (initialContact: Contact)
    (onEdit: IWin32Window -> Contact -> Contact option)
    (onToggleFavorite: IWin32Window -> Contact -> Result<Contact, string>)
    (onDelete: Contact -> Result<unit, string>)
    : unit =

    use dialog = makeDialog "Contact Details" (Size(720, 660))

    let backButton = makeButton Secondary "‹  Back to Contacts" (Size(170, 38))
    backButton.Location <- Point(30, 24)
    dialog.Controls.Add(backButton)

    let pageTitle = makeLabel Fonts.heading Colors.darkText "Contact Details"
    pageTitle.Location <- Point(30, 82)
    dialog.Controls.Add(pageTitle)

    let profileCard = makeCard Padding.Empty
    profileCard.Location <- Point(30, 132)
    profileCard.Size <- Size(660, 142)
    dialog.Controls.Add(profileCard)

    let avatar = makeAvatar 92 initialContact.Name
    avatar.Location <- Point(26, 24)
    profileCard.Controls.Add(avatar)

    let nameLabel = new Label()
    nameLabel.Font <- Fonts.heading
    nameLabel.ForeColor <- Colors.darkText
    nameLabel.Location <- Point(144, 38)
    nameLabel.Size <- Size(480, 38)
    nameLabel.AutoEllipsis <- true
    profileCard.Controls.Add(nameLabel)

    let profileCaption = makeCaption "CONTACT PROFILE"
    profileCaption.Location <- Point(147, 81)
    profileCard.Controls.Add(profileCaption)

    let infoCard = makeCard Padding.Empty
    infoCard.Location <- Point(30, 292)
    infoCard.Size <- Size(660, 252)
    dialog.Controls.Add(infoCard)

    let phoneRow, phoneValue = makeDetailRow "Phone Number" "" 610 28
    phoneRow.Location <- Point(24, 18)
    infoCard.Controls.Add(phoneRow)

    let emailRow, emailValue = makeDetailRow "Email Address" "" 610 28
    emailRow.Location <- Point(24, 82)
    infoCard.Controls.Add(emailRow)

    let addressRow, addressValue = makeDetailRow "Physical Address" "" 610 54
    addressRow.Location <- Point(24, 146)
    infoCard.Controls.Add(addressRow)

    let favoriteButton = makeButton Secondary "" (Size(188, 42))
    favoriteButton.Location <- Point(30, 578)
    dialog.Controls.Add(favoriteButton)

    let editButton = makeButton Primary "Edit Contact" (Size(150, 42))
    editButton.Location <- Point(372, 578)
    dialog.Controls.Add(editButton)

    let deleteButton = makeButton Danger "Delete Contact" (Size(150, 42))
    deleteButton.Location <- Point(540, 578)
    dialog.Controls.Add(deleteButton)

    let mutable currentContact = initialContact

    let renderContact (contact: Contact) =
        currentContact <- contact
        avatar.Text <- contactInitials contact.Name
        nameLabel.Text <- contact.Name
        phoneValue.Text <- contact.PhoneNumber
        emailValue.Text <- displayOptional "—" contact.Email
        addressValue.Text <- displayOptional "—" contact.PhysicalAddress
        favoriteButton.Text <-
            if contact.IsFavorite then "★  Unfavorite"
            else "☆  Add to Favorites"

    renderContact initialContact

    favoriteButton.Click.Add(fun _ ->
        match onToggleFavorite dialog currentContact with
        | Ok updated -> renderContact updated
        | Error message when message <> "" ->
            MessageBox.Show(dialog, message, "Favorite Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            |> ignore
        | Error _ -> ())

    editButton.Click.Add(fun _ ->
        match onEdit dialog currentContact with
        | Some updated -> renderContact updated
        | None -> ())

    deleteButton.Click.Add(fun _ ->
        if confirmAction dialog "Delete Contact" (sprintf "Are you sure you want to delete %s?" currentContact.Name) then
            match onDelete currentContact with
            | Ok () -> dialog.Close()
            | Error message ->
                MessageBox.Show(
                    dialog,
                    message,
                    "Delete Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error)
                |> ignore)

    backButton.Click.Add(fun _ -> dialog.Close())
    dialog.CancelButton <- backButton
    dialog.ShowDialog(owner) |> ignore
