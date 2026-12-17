module Gui.ContactDetails

open System
open System.Drawing
open System.Windows.Forms
open Domain
open StoreController
open Gui.Theme
open Gui.Controls

type private DetailsFrame = {
    Dialog: Form
    SetContact: Contact -> unit
    SetCaption: string -> unit
}

let private buildDetailsFrame (titleText: string) (headingText: string) (initialContact: Contact) : DetailsFrame =
    let dialog = makeDialog titleText (Size(720, 660))

    let backButton = makeButton Secondary "‹  Back to Contacts" (Size(170, 38))
    backButton.Location <- Point(30, 24)
    dialog.Controls.Add(backButton)

    let pageTitle = makeLabel Fonts.heading Colors.darkText headingText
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

    let phoneRow, phoneValue, phoneCopy = makeCopyableDetailRow "Phone Number" 610 28
    phoneRow.Location <- Point(24, 18)
    infoCard.Controls.Add(phoneRow)

    let emailRow, emailValue, emailCopy = makeCopyableDetailRow "Email Address" 610 28
    emailRow.Location <- Point(24, 82)
    infoCard.Controls.Add(emailRow)

    let addressRow, addressValue, addressCopy = makeCopyableDetailRow "Physical Address" 610 54
    addressRow.Location <- Point(24, 146)
    infoCard.Controls.Add(addressRow)

    let mutable boundContact = initialContact
    wireCopyButton phoneCopy (fun () -> boundContact.PhoneNumber)
    wireCopyButton emailCopy (fun () -> boundContact.Email |> Option.defaultValue "")
    wireCopyButton addressCopy (fun () -> boundContact.PhysicalAddress |> Option.defaultValue "")

    backButton.Click.Add(fun _ -> dialog.Close())
    dialog.CancelButton <- backButton

    let setContact (contact: Contact) =
        boundContact <- contact
        avatar.Text <- contactInitials contact.Name
        nameLabel.Text <- contact.Name
        phoneValue.Text <- contact.PhoneNumber
        emailValue.Text <- displayOptional "—" contact.Email
        addressValue.Text <- displayOptional "—" contact.PhysicalAddress
        emailCopy.Enabled <- contact.Email |> Option.exists (fun s -> not (String.IsNullOrWhiteSpace s))
        addressCopy.Enabled <- contact.PhysicalAddress |> Option.exists (fun s -> not (String.IsNullOrWhiteSpace s))

    setContact initialContact

    { Dialog = dialog
      SetContact = setContact
      SetCaption = fun text -> profileCaption.Text <- text }

let showDialog
    (owner: IWin32Window)
    (initialContact: Contact)
    (onEdit: IWin32Window -> Contact -> Contact option)
    (onToggleFavorite: IWin32Window -> Contact -> Result<Contact, string>)
    (onDelete: Contact -> Result<unit, string>)
    : unit =

    let frame = buildDetailsFrame "Contact Details" "Contact Details" initialContact
    use dialog = frame.Dialog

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
        frame.SetContact contact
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

    dialog.ShowDialog(owner) |> ignore

let showTrashedDialog
    (owner: IWin32Window)
    (trashed: TrashedContact)
    (onRestore: IWin32Window -> Contact -> Result<unit, string>)
    : unit =

    let frame = buildDetailsFrame "Trashed Contact" "Trashed Contact" trashed.Contact
    use dialog = frame.Dialog

    let daysLeft = Persistence.daysRemainingInTrash DateTimeOffset.UtcNow trashed
    let dayNoun = if daysLeft = 1 then "DAY" else "DAYS"
    frame.SetCaption (sprintf "IN TRASH · %d %s LEFT" daysLeft dayNoun)

    let restoreButton = makeButton Primary "Restore Contact" (Size(172, 42))
    restoreButton.Location <- Point(518, 578)
    dialog.Controls.Add(restoreButton)

    restoreButton.Click.Add(fun _ ->
        match onRestore dialog trashed.Contact with
        | Ok () -> dialog.Close()
        | Error message when message <> "" ->
            MessageBox.Show(dialog, message, "Restore Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            |> ignore
        | Error _ -> ())

    dialog.ShowDialog(owner) |> ignore
