open System
open System.Drawing
open System.Drawing.Drawing2D
open System.Windows.Forms

type Contact = { FullName: string; PhoneNumber: string; EmailAddress: string; PhysicalAddress: string }

[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let backgroundColor = Color.FromArgb(245, 248, 252)
    let blueColor = Color.FromArgb(37, 99, 235)
    let darkTextColor = Color.FromArgb(31, 48, 74)
    let mutedTextColor = Color.FromArgb(105, 121, 143)
    let borderColor = Color.FromArgb(226, 232, 240)

    let mutable contacts =
        [ { FullName = "Maya Hassan"; PhoneNumber = "+20 100 000 0101"; EmailAddress = "maya.hassan@example.com"; PhysicalAddress = "Maadi, Cairo" }
          { FullName = "Omar Khalil"; PhoneNumber = "+20 100 000 0102"; EmailAddress = "omar.khalil@example.com"; PhysicalAddress = "Heliopolis, Cairo" }
          { FullName = "Nour El-Sayed"; PhoneNumber = "+20 100 000 0103"; EmailAddress = "nour.elsayed@example.com"; PhysicalAddress = "Zamalek, Cairo" }
          { FullName = "Karim Nabil"; PhoneNumber = "+20 100 000 0104"; EmailAddress = "karim.nabil@example.com"; PhysicalAddress = "Nasr City, Cairo" }
          { FullName = "Salma Farouk"; PhoneNumber = "+20 100 000 0105"; EmailAddress = "salma.farouk@example.com"; PhysicalAddress = "Dokki, Giza" }
          { FullName = "Youssef Adel"; PhoneNumber = "+20 100 000 0106"; EmailAddress = "youssef.adel@example.com"; PhysicalAddress = "New Cairo" } ]

    let form = new Form()
    form.Text <- "Contact Manager"
    form.ClientSize <- Size(1200, 750)
    form.MinimumSize <- Size(1000, 650)
    form.StartPosition <- FormStartPosition.CenterScreen
    form.BackColor <- backgroundColor
    form.Font <- new Font("Segoe UI", 10.0F)

    let page = new TableLayoutPanel()
    page.Dock <- DockStyle.Fill
    page.Padding <- Padding(26)
    page.ColumnCount <- 1
    page.RowCount <- 4
    page.BackColor <- backgroundColor
    page.RowStyles.Add(RowStyle(SizeType.Absolute, 96.0F)) |> ignore
    page.RowStyles.Add(RowStyle(SizeType.Absolute, 88.0F)) |> ignore
    page.RowStyles.Add(RowStyle(SizeType.Percent, 100.0F)) |> ignore
    page.RowStyles.Add(RowStyle(SizeType.Absolute, 58.0F)) |> ignore
    form.Controls.Add(page)

    let header = new Panel()
    header.Dock <- DockStyle.Fill
    header.Margin <- Padding(0, 0, 0, 12)
    page.Controls.Add(header, 0, 0)

    let title = new Label()
    title.Text <- "Contact Manager"
    title.Font <- new Font("Segoe UI", 24.0F, FontStyle.Bold)
    title.ForeColor <- darkTextColor
    title.AutoSize <- true
    title.Location <- Point(0, 5)
    header.Controls.Add(title)

    let subtitle = new Label()
    subtitle.Text <- sprintf "Your contacts, all in one place  ·  %d total contacts" contacts.Length
    subtitle.Font <- new Font("Segoe UI", 10.0F)
    subtitle.ForeColor <- mutedTextColor
    subtitle.AutoSize <- true
    subtitle.Location <- Point(2, 55)
    header.Controls.Add(subtitle)

    let totalPanel = new Panel()
    totalPanel.Size <- Size(160, 64)
    totalPanel.BackColor <- Color.White
    totalPanel.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right
    totalPanel.Location <- Point(header.ClientSize.Width - 160, 12)
    totalPanel.BorderStyle <- BorderStyle.FixedSingle
    header.Controls.Add(totalPanel)
    header.Resize.Add(fun _ -> totalPanel.Left <- header.ClientSize.Width - totalPanel.Width)

    let totalNumber = new Label()
    totalNumber.Text <- sprintf "%02d" contacts.Length
    totalNumber.Font <- new Font("Segoe UI", 20.0F, FontStyle.Bold)
    totalNumber.ForeColor <- blueColor
    totalNumber.AutoSize <- true
    totalNumber.Location <- Point(14, 6)
    totalPanel.Controls.Add(totalNumber)

    let totalCaption = new Label()
    totalCaption.Text <- "TOTAL CONTACTS"
    totalCaption.Font <- new Font("Segoe UI", 8.0F, FontStyle.Bold)
    totalCaption.ForeColor <- mutedTextColor
    totalCaption.AutoSize <- true
    totalCaption.Location <- Point(57, 25)
    totalPanel.Controls.Add(totalCaption)

    let toolbar = new Panel()
    toolbar.Dock <- DockStyle.Fill
    toolbar.Margin <- Padding(0, 0, 0, 12)
    page.Controls.Add(toolbar, 0, 1)

    let searchLabel = new Label()
    searchLabel.Text <- "Search contacts"
    searchLabel.AutoSize <- true
    searchLabel.ForeColor <- darkTextColor
    searchLabel.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
    searchLabel.Location <- Point(0, 0)
    toolbar.Controls.Add(searchLabel)

    let searchBox = new TextBox()
    searchBox.PlaceholderText <- "Search contacts..."
    searchBox.Font <- new Font("Segoe UI", 10.0F)
    searchBox.Size <- Size(310, 34)
    searchBox.Location <- Point(0, 27)
    searchBox.Anchor <- AnchorStyles.Left ||| AnchorStyles.Top
    toolbar.Controls.Add(searchBox)

    let searchByLabel = new Label()
    searchByLabel.Text <- "Search by:"
    searchByLabel.AutoSize <- true
    searchByLabel.ForeColor <- mutedTextColor
    searchByLabel.Location <- Point(335, 34)
    toolbar.Controls.Add(searchByLabel)

    let nameOption = new RadioButton()
    nameOption.Text <- "Name"
    nameOption.Checked <- true
    nameOption.AutoSize <- true
    nameOption.Location <- Point(416, 32)
    nameOption.ForeColor <- darkTextColor
    toolbar.Controls.Add(nameOption)

    let phoneOption = new RadioButton()
    phoneOption.Text <- "Phone"
    phoneOption.AutoSize <- true
    phoneOption.Location <- Point(488, 32)
    phoneOption.ForeColor <- darkTextColor
    toolbar.Controls.Add(phoneOption)

    let addButton = new Button()
    addButton.Text <- "+  Add New Contact"
    addButton.Size <- Size(174, 40)
    addButton.Location <- Point(toolbar.ClientSize.Width - 174, 24)
    addButton.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right
    addButton.BackColor <- blueColor
    addButton.ForeColor <- Color.White
    addButton.FlatStyle <- FlatStyle.Flat
    addButton.FlatAppearance.BorderSize <- 0
    addButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
    toolbar.Controls.Add(addButton)
    toolbar.Resize.Add(fun _ -> addButton.Left <- toolbar.ClientSize.Width - addButton.Width)

    let tablePanel = new Panel()
    tablePanel.Dock <- DockStyle.Fill
    tablePanel.Margin <- Padding(0, 0, 0, 12)
    tablePanel.BackColor <- Color.White
    page.Controls.Add(tablePanel, 0, 2)

    let contactsGrid = new DataGridView()
    contactsGrid.Dock <- DockStyle.Fill
    contactsGrid.BackgroundColor <- Color.White
    contactsGrid.BorderStyle <- BorderStyle.None
    contactsGrid.CellBorderStyle <- DataGridViewCellBorderStyle.SingleHorizontal
    contactsGrid.GridColor <- borderColor
    contactsGrid.RowHeadersVisible <- false
    contactsGrid.AllowUserToAddRows <- false
    contactsGrid.AllowUserToDeleteRows <- false
    contactsGrid.AllowUserToResizeRows <- false
    contactsGrid.ReadOnly <- true
    contactsGrid.MultiSelect <- false
    contactsGrid.SelectionMode <- DataGridViewSelectionMode.FullRowSelect
    contactsGrid.AutoSizeColumnsMode <- DataGridViewAutoSizeColumnsMode.Fill
    contactsGrid.ColumnHeadersHeight <- 48
    contactsGrid.RowTemplate.Height <- 56
    contactsGrid.EnableHeadersVisualStyles <- false
    contactsGrid.ColumnHeadersBorderStyle <- DataGridViewHeaderBorderStyle.None
    contactsGrid.ColumnHeadersDefaultCellStyle.BackColor <- Color.FromArgb(247, 249, 252)
    contactsGrid.ColumnHeadersDefaultCellStyle.ForeColor <- mutedTextColor
    contactsGrid.ColumnHeadersDefaultCellStyle.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
    contactsGrid.ColumnHeadersDefaultCellStyle.SelectionBackColor <- Color.FromArgb(247, 249, 252)
    contactsGrid.DefaultCellStyle.BackColor <- Color.White
    contactsGrid.DefaultCellStyle.ForeColor <- darkTextColor
    contactsGrid.DefaultCellStyle.Font <- new Font("Segoe UI", 9.0F)
    contactsGrid.DefaultCellStyle.SelectionBackColor <- Color.FromArgb(239, 246, 255)
    contactsGrid.DefaultCellStyle.SelectionForeColor <- darkTextColor
    contactsGrid.DefaultCellStyle.Padding <- Padding(8, 0, 8, 0)
    contactsGrid.RowsDefaultCellStyle.BackColor <- Color.White
    contactsGrid.AlternatingRowsDefaultCellStyle.BackColor <- Color.FromArgb(252, 253, 255)
    contactsGrid.Columns.Add("ContactName", "Contact Name") |> ignore
    contactsGrid.Columns.Add("PhoneNumber", "Phone Number") |> ignore
    contactsGrid.Columns.Add("EmailAddress", "Email Address") |> ignore
    contactsGrid.Columns.Add("Address", "Address") |> ignore

    let actionColumn = new DataGridViewButtonColumn()
    actionColumn.Name <- "Action"
    actionColumn.HeaderText <- "Action"
    actionColumn.Text <- "View Details"
    actionColumn.UseColumnTextForButtonValue <- true
    actionColumn.FlatStyle <- FlatStyle.Flat
    actionColumn.DefaultCellStyle.ForeColor <- blueColor
    actionColumn.DefaultCellStyle.SelectionForeColor <- blueColor
    actionColumn.DefaultCellStyle.Alignment <- DataGridViewContentAlignment.MiddleCenter
    actionColumn.FillWeight <- 80.0F
    contactsGrid.Columns.Add(actionColumn) |> ignore
    for column in contactsGrid.Columns do
        column.SortMode <- DataGridViewColumnSortMode.NotSortable
    tablePanel.Controls.Add(contactsGrid)

    let footer = new Panel()
    footer.Dock <- DockStyle.Fill
    page.Controls.Add(footer, 0, 3)

    let pageSummary = new Label()
    pageSummary.Text <- sprintf "Showing %d of %d contacts" contacts.Length contacts.Length
    pageSummary.AutoSize <- true
    pageSummary.ForeColor <- mutedTextColor
    pageSummary.Location <- Point(0, 17)
    footer.Controls.Add(pageSummary)

    let pagination = new FlowLayoutPanel()
    pagination.FlowDirection <- FlowDirection.LeftToRight
    pagination.WrapContents <- false
    pagination.AutoSize <- true
    pagination.Anchor <- AnchorStyles.Top ||| AnchorStyles.Right
    pagination.Location <- Point(footer.ClientSize.Width - 212, 8)
    footer.Controls.Add(pagination)
    footer.Resize.Add(fun _ -> pagination.Left <- footer.ClientSize.Width - pagination.Width)

    let makePageButton (caption: string) (isCurrent: bool) =
        let button = new Button()
        button.Text <- caption
        button.Size <- Size(38, 36)
        button.Margin <- Padding(3, 0, 3, 0)
        button.FlatStyle <- FlatStyle.Flat
        button.FlatAppearance.BorderColor <- borderColor
        button.FlatAppearance.BorderSize <- 1
        button.BackColor <- if isCurrent then blueColor else Color.White
        button.ForeColor <- if isCurrent then Color.White else darkTextColor
        button.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        button.Enabled <- isCurrent
        button

    for caption, isCurrent in [ "‹", false; "1", true; "2", false; "3", false; "›", false ] do
        pagination.Controls.Add(makePageButton caption isCurrent)

    let refreshContacts () =
        contactsGrid.Rows.Clear()
        let searchText = searchBox.Text.Trim()
        let mutable displayedCount = 0

        for contactIndex, contact in List.indexed contacts do
            let searchableValue = if phoneOption.Checked then contact.PhoneNumber else contact.FullName
            if String.IsNullOrWhiteSpace(searchText)
               || searchableValue.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) then
                let rowIndex = contactsGrid.Rows.Add(contact.FullName, contact.PhoneNumber, contact.EmailAddress, contact.PhysicalAddress, "View Details")
                contactsGrid.Rows.[rowIndex].Tag <- contactIndex
                displayedCount <- displayedCount + 1

        pageSummary.Text <- sprintf "Showing %d of %d contacts" displayedCount contacts.Length
        totalNumber.Text <- sprintf "%02d" contacts.Length
        subtitle.Text <- sprintf "Your contacts, all in one place  ·  %d total contacts" contacts.Length

    searchBox.TextChanged.Add(fun _ -> refreshContacts())
    nameOption.CheckedChanged.Add(fun _ -> refreshContacts())
    phoneOption.CheckedChanged.Add(fun _ -> refreshContacts())

    let showAddContactForm () =
        let addForm = new Form()
        addForm.Text <- "Add New Contact"
        addForm.ClientSize <- Size(560, 650)
        addForm.FormBorderStyle <- FormBorderStyle.FixedDialog
        addForm.MaximizeBox <- false
        addForm.MinimizeBox <- false
        addForm.StartPosition <- FormStartPosition.CenterParent
        addForm.BackColor <- backgroundColor
        addForm.Font <- new Font("Segoe UI", 10.0F)

        let formTitle = new Label()
        formTitle.Text <- "Add New Contact"
        formTitle.Font <- new Font("Segoe UI", 21.0F, FontStyle.Bold)
        formTitle.ForeColor <- darkTextColor
        formTitle.AutoSize <- true
        formTitle.Location <- Point(32, 24)
        addForm.Controls.Add(formTitle)

        let formSubtitle = new Label()
        formSubtitle.Text <- "Enter the contact details below."
        formSubtitle.ForeColor <- mutedTextColor
        formSubtitle.AutoSize <- true
        formSubtitle.Location <- Point(34, 67)
        addForm.Controls.Add(formSubtitle)

        let createFieldLabel text top =
            let fieldLabel = new Label()
            fieldLabel.Text <- text
            fieldLabel.AutoSize <- true
            fieldLabel.ForeColor <- darkTextColor
            fieldLabel.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
            fieldLabel.Location <- Point(34, top)
            addForm.Controls.Add(fieldLabel)
            fieldLabel

        let createTextBox top height multiline =
            let textBox = new TextBox()
            textBox.Font <- new Font("Segoe UI", 10.0F)
            textBox.Location <- Point(34, top)
            textBox.Size <- Size(492, height)
            textBox.Multiline <- multiline
            if multiline then
                textBox.ScrollBars <- ScrollBars.Vertical
            addForm.Controls.Add(textBox)
            textBox

        createFieldLabel "Full Name" 112 |> ignore
        let fullNameBox = createTextBox 136 34 false
        fullNameBox.PlaceholderText <- "Enter full name"

        createFieldLabel "Phone Number" 190 |> ignore
        let phoneBox = createTextBox 214 34 false
        phoneBox.PlaceholderText <- "Enter phone number"

        createFieldLabel "Email Address" 268 |> ignore
        let emailBox = createTextBox 292 34 false
        emailBox.PlaceholderText <- "Enter email address"

        createFieldLabel "Physical Address" 346 |> ignore
        let addressBox = createTextBox 370 100 true
        addressBox.PlaceholderText <- "Enter physical address"

        let saveButton = new Button()
        saveButton.Text <- "Save Contact"
        saveButton.Size <- Size(148, 42)
        saveButton.Location <- Point(220, 570)
        saveButton.BackColor <- blueColor
        saveButton.ForeColor <- Color.White
        saveButton.FlatStyle <- FlatStyle.Flat
        saveButton.FlatAppearance.BorderSize <- 0
        saveButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        addForm.Controls.Add(saveButton)

        let cancelButton = new Button()
        cancelButton.Text <- "Cancel"
        cancelButton.Size <- Size(112, 42)
        cancelButton.Location <- Point(376, 570)
        cancelButton.BackColor <- Color.White
        cancelButton.ForeColor <- darkTextColor
        cancelButton.FlatStyle <- FlatStyle.Flat
        cancelButton.FlatAppearance.BorderColor <- borderColor
        cancelButton.FlatAppearance.BorderSize <- 1
        cancelButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        addForm.Controls.Add(cancelButton)
        addForm.CancelButton <- cancelButton

        saveButton.Click.Add(fun _ ->
            let newContact =
                { FullName = fullNameBox.Text.Trim()
                  PhoneNumber = phoneBox.Text.Trim()
                  EmailAddress = emailBox.Text.Trim()
                  PhysicalAddress = addressBox.Text.Trim() }

            if String.IsNullOrWhiteSpace(newContact.FullName)
               || String.IsNullOrWhiteSpace(newContact.PhoneNumber)
               || String.IsNullOrWhiteSpace(newContact.EmailAddress)
               || String.IsNullOrWhiteSpace(newContact.PhysicalAddress) then
                MessageBox.Show(
                    "All fields are required. Please complete each field before saving.",
                    "Missing Contact Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                |> ignore
            else
                contacts <- contacts @ [ newContact ]
                searchBox.Clear()
                nameOption.Checked <- true
                refreshContacts ()
                addForm.Close())

        cancelButton.Click.Add(fun _ -> addForm.Close())
        addForm.AcceptButton <- saveButton
        addForm.ShowDialog(form) |> ignore

    let showEditContactForm (contact: Contact) (owner: Form) =
        let editForm = new Form()
        editForm.Text <- "Edit Contact"
        editForm.ClientSize <- Size(560, 650)
        editForm.FormBorderStyle <- FormBorderStyle.FixedDialog
        editForm.MaximizeBox <- false
        editForm.MinimizeBox <- false
        editForm.StartPosition <- FormStartPosition.CenterParent
        editForm.BackColor <- backgroundColor
        editForm.Font <- new Font("Segoe UI", 10.0F)

        let formTitle = new Label()
        formTitle.Text <- "Edit Contact"
        formTitle.Font <- new Font("Segoe UI", 21.0F, FontStyle.Bold)
        formTitle.ForeColor <- darkTextColor
        formTitle.AutoSize <- true
        formTitle.Location <- Point(32, 24)
        editForm.Controls.Add(formTitle)

        let formSubtitle = new Label()
        formSubtitle.Text <- "Update the contact details below."
        formSubtitle.ForeColor <- mutedTextColor
        formSubtitle.AutoSize <- true
        formSubtitle.Location <- Point(34, 67)
        editForm.Controls.Add(formSubtitle)

        let createFieldLabel text top =
            let fieldLabel = new Label()
            fieldLabel.Text <- text
            fieldLabel.AutoSize <- true
            fieldLabel.ForeColor <- darkTextColor
            fieldLabel.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
            fieldLabel.Location <- Point(34, top)
            editForm.Controls.Add(fieldLabel)

        let createTextBox top height multiline value =
            let textBox = new TextBox()
            textBox.Font <- new Font("Segoe UI", 10.0F)
            textBox.Location <- Point(34, top)
            textBox.Size <- Size(492, height)
            textBox.Multiline <- multiline
            textBox.Text <- value
            if multiline then
                textBox.ScrollBars <- ScrollBars.Vertical
            editForm.Controls.Add(textBox)
            textBox

        createFieldLabel "Full Name" 112
        let fullNameBox = createTextBox 136 34 false contact.FullName

        createFieldLabel "Phone Number" 190
        let phoneBox = createTextBox 214 34 false contact.PhoneNumber

        createFieldLabel "Email Address" 268
        let emailBox = createTextBox 292 34 false contact.EmailAddress

        createFieldLabel "Physical Address" 346
        let addressBox = createTextBox 370 100 true contact.PhysicalAddress

        let saveButton = new Button()
        saveButton.Text <- "Save Changes"
        saveButton.Size <- Size(148, 42)
        saveButton.Location <- Point(220, 570)
        saveButton.BackColor <- blueColor
        saveButton.ForeColor <- Color.White
        saveButton.FlatStyle <- FlatStyle.Flat
        saveButton.FlatAppearance.BorderSize <- 0
        saveButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        editForm.Controls.Add(saveButton)

        let cancelButton = new Button()
        cancelButton.Text <- "Cancel"
        cancelButton.Size <- Size(112, 42)
        cancelButton.Location <- Point(376, 570)
        cancelButton.BackColor <- Color.White
        cancelButton.ForeColor <- darkTextColor
        cancelButton.FlatStyle <- FlatStyle.Flat
        cancelButton.FlatAppearance.BorderColor <- borderColor
        cancelButton.FlatAppearance.BorderSize <- 1
        cancelButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        editForm.Controls.Add(cancelButton)
        editForm.CancelButton <- cancelButton

        let mutable editedContact = None
        saveButton.Click.Add(fun _ ->
            let updatedContact =
                { FullName = fullNameBox.Text.Trim()
                  PhoneNumber = phoneBox.Text.Trim()
                  EmailAddress = emailBox.Text.Trim()
                  PhysicalAddress = addressBox.Text.Trim() }

            if String.IsNullOrWhiteSpace(updatedContact.FullName)
               || String.IsNullOrWhiteSpace(updatedContact.PhoneNumber)
               || String.IsNullOrWhiteSpace(updatedContact.EmailAddress)
               || String.IsNullOrWhiteSpace(updatedContact.PhysicalAddress) then
                MessageBox.Show(
                    "All fields are required. Please complete each field before saving.",
                    "Missing Contact Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                )
                |> ignore
            else
                editedContact <- Some updatedContact
                editForm.Close())

        cancelButton.Click.Add(fun _ -> editForm.Close())
        editForm.AcceptButton <- saveButton
        editForm.ShowDialog(owner) |> ignore
        editedContact

    let getContactInitials (contact: Contact) =
        let nameParts = contact.FullName.Split([| ' ' |], StringSplitOptions.RemoveEmptyEntries)
        if nameParts.Length >= 2 then
            sprintf "%c%c" nameParts.[0].[0] nameParts.[nameParts.Length - 1].[0]
        elif contact.FullName.Length >= 2 then
            contact.FullName.Substring(0, 2)
        else
            contact.FullName.ToUpperInvariant()
    let showContactDetails (contactIndex: int) =
        let contact = contacts.[contactIndex]
        let detailsForm = new Form()
        detailsForm.Text <- "Contact Details"
        detailsForm.ClientSize <- Size(720, 700)
        detailsForm.FormBorderStyle <- FormBorderStyle.FixedDialog
        detailsForm.MaximizeBox <- false
        detailsForm.MinimizeBox <- false
        detailsForm.StartPosition <- FormStartPosition.CenterParent
        detailsForm.BackColor <- backgroundColor
        detailsForm.Font <- new Font("Segoe UI", 10.0F)

        let backButton = new Button()
        backButton.Text <- "‹  Back to Contacts"
        backButton.Size <- Size(170, 38)
        backButton.Location <- Point(30, 24)
        backButton.BackColor <- Color.White
        backButton.ForeColor <- darkTextColor
        backButton.FlatStyle <- FlatStyle.Flat
        backButton.FlatAppearance.BorderColor <- borderColor
        backButton.FlatAppearance.BorderSize <- 1
        backButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        detailsForm.Controls.Add(backButton)

        let pageTitle = new Label()
        pageTitle.Text <- "Contact Details"
        pageTitle.Font <- new Font("Segoe UI", 21.0F, FontStyle.Bold)
        pageTitle.ForeColor <- darkTextColor
        pageTitle.AutoSize <- true
        pageTitle.Location <- Point(30, 82)
        detailsForm.Controls.Add(pageTitle)

        let profilePanel = new Panel()
        profilePanel.Location <- Point(30, 132)
        profilePanel.Size <- Size(660, 142)
        profilePanel.BackColor <- Color.White
        profilePanel.BorderStyle <- BorderStyle.FixedSingle
        detailsForm.Controls.Add(profilePanel)

        let initials = getContactInitials contact

        let avatar = new Label()
        avatar.Text <- initials.ToUpperInvariant()
        avatar.Size <- Size(92, 92)
        avatar.Location <- Point(26, 24)
        avatar.BackColor <- Color.FromArgb(219, 234, 254)
        avatar.ForeColor <- blueColor
        avatar.Font <- new Font("Segoe UI", 23.0F, FontStyle.Bold)
        avatar.TextAlign <- ContentAlignment.MiddleCenter
        let avatarPath = new GraphicsPath()
        avatarPath.AddEllipse(0, 0, avatar.Width, avatar.Height)
        avatar.Region <- new Region(avatarPath)
        avatarPath.Dispose()
        profilePanel.Controls.Add(avatar)

        let nameLabel = new Label()
        nameLabel.Text <- contact.FullName
        nameLabel.Font <- new Font("Segoe UI", 21.0F, FontStyle.Bold)
        nameLabel.ForeColor <- darkTextColor
        nameLabel.Location <- Point(144, 38)
        nameLabel.Size <- Size(480, 36)
        nameLabel.AutoEllipsis <- true
        profilePanel.Controls.Add(nameLabel)

        let profileCaption = new Label()
        profileCaption.Text <- "CONTACT PROFILE"
        profileCaption.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        profileCaption.ForeColor <- mutedTextColor
        profileCaption.AutoSize <- true
        profileCaption.Location <- Point(147, 79)
        profilePanel.Controls.Add(profileCaption)

        let informationPanel = new Panel()
        informationPanel.Location <- Point(30, 292)
        informationPanel.Size <- Size(660, 252)
        informationPanel.BackColor <- Color.White
        informationPanel.BorderStyle <- BorderStyle.FixedSingle
        detailsForm.Controls.Add(informationPanel)

        let phoneCaption = new Label()
        phoneCaption.Text <- "PHONE NUMBER"
        phoneCaption.Font <- new Font("Segoe UI", 8.0F, FontStyle.Bold)
        phoneCaption.ForeColor <- mutedTextColor
        phoneCaption.AutoSize <- true
        phoneCaption.Location <- Point(24, 18)
        informationPanel.Controls.Add(phoneCaption)

        let phoneValue = new Label()
        phoneValue.Text <- contact.PhoneNumber
        phoneValue.Font <- new Font("Segoe UI", 11.0F)
        phoneValue.ForeColor <- darkTextColor
        phoneValue.Location <- Point(24, 40)
        phoneValue.Size <- Size(600, 28)
        phoneValue.AutoEllipsis <- true
        informationPanel.Controls.Add(phoneValue)

        let emailCaption = new Label()
        emailCaption.Text <- "EMAIL ADDRESS"
        emailCaption.Font <- new Font("Segoe UI", 8.0F, FontStyle.Bold)
        emailCaption.ForeColor <- mutedTextColor
        emailCaption.AutoSize <- true
        emailCaption.Location <- Point(24, 82)
        informationPanel.Controls.Add(emailCaption)

        let emailValue = new Label()
        emailValue.Text <- contact.EmailAddress
        emailValue.Font <- new Font("Segoe UI", 11.0F)
        emailValue.ForeColor <- darkTextColor
        emailValue.Location <- Point(24, 104)
        emailValue.Size <- Size(600, 28)
        emailValue.AutoEllipsis <- true
        informationPanel.Controls.Add(emailValue)

        let addressCaption = new Label()
        addressCaption.Text <- "PHYSICAL ADDRESS"
        addressCaption.Font <- new Font("Segoe UI", 8.0F, FontStyle.Bold)
        addressCaption.ForeColor <- mutedTextColor
        addressCaption.AutoSize <- true
        addressCaption.Location <- Point(24, 146)
        informationPanel.Controls.Add(addressCaption)

        let addressValue = new Label()
        addressValue.Text <- contact.PhysicalAddress
        addressValue.Font <- new Font("Segoe UI", 11.0F)
        addressValue.ForeColor <- darkTextColor
        addressValue.Location <- Point(24, 168)
        addressValue.Size <- Size(600, 54)
        addressValue.AutoEllipsis <- true
        informationPanel.Controls.Add(addressValue)

        let editButton = new Button()
        editButton.Text <- "Edit Contact"
        editButton.Size <- Size(150, 42)
        editButton.Location <- Point(342, 584)
        editButton.BackColor <- blueColor
        editButton.ForeColor <- Color.White
        editButton.FlatStyle <- FlatStyle.Flat
        editButton.FlatAppearance.BorderSize <- 0
        editButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        detailsForm.Controls.Add(editButton)
        editButton.Click.Add(fun _ ->
            match showEditContactForm contacts.[contactIndex] detailsForm with
            | Some updatedContact ->
                contacts <-
                    contacts
                    |> List.mapi (fun index existingContact ->
                        if index = contactIndex then updatedContact else existingContact)
                refreshContacts ()
                avatar.Text <- (getContactInitials updatedContact).ToUpperInvariant()
                nameLabel.Text <- updatedContact.FullName
                phoneValue.Text <- updatedContact.PhoneNumber
                emailValue.Text <- updatedContact.EmailAddress
                addressValue.Text <- updatedContact.PhysicalAddress
            | None -> ())

        let deleteButton = new Button()
        deleteButton.Text <- "Delete Contact"
        deleteButton.Size <- Size(150, 42)
        deleteButton.Location <- Point(510, 584)
        deleteButton.BackColor <- Color.FromArgb(220, 53, 69)
        deleteButton.ForeColor <- Color.White
        deleteButton.FlatStyle <- FlatStyle.Flat
        deleteButton.FlatAppearance.BorderSize <- 0
        deleteButton.Font <- new Font("Segoe UI", 9.0F, FontStyle.Bold)
        detailsForm.Controls.Add(deleteButton)

        deleteButton.Click.Add(fun _ ->
            let confirmation =
                MessageBox.Show(
                    detailsForm,
                    "Are you sure you want to delete this contact?",
                    "Delete Contact",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning)

            if confirmation = DialogResult.Yes then
                contacts <-
                    contacts
                    |> List.indexed
                    |> List.choose (fun (index, existingContact) ->
                        if index = contactIndex then None else Some existingContact)
                refreshContacts ()
                detailsForm.Close())

        backButton.Click.Add(fun _ -> detailsForm.Close())
        detailsForm.CancelButton <- backButton
        detailsForm.ShowDialog(form) |> ignore

    contactsGrid.CellContentClick.Add(fun eventArgs ->
        if eventArgs.ColumnIndex = actionColumn.Index && eventArgs.RowIndex >= 0 then
            let contactIndex = unbox<int> contactsGrid.Rows.[eventArgs.RowIndex].Tag
            showContactDetails contactIndex)
    addButton.Click.Add(fun _ -> showAddContactForm ())
    refreshContacts ()
    Application.Run(form)
    0
