open System
open System.Drawing
open System.Windows.Forms

[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let backgroundColor = Color.FromArgb(245, 248, 252)
    let blueColor = Color.FromArgb(37, 99, 235)
    let darkTextColor = Color.FromArgb(31, 48, 74)
    let mutedTextColor = Color.FromArgb(105, 121, 143)
    let borderColor = Color.FromArgb(226, 232, 240)

    let sampleContacts =
        [| ("Maya Hassan", "+20 100 000 0101", "maya.hassan@example.com", "Maadi, Cairo")
           ("Omar Khalil", "+20 100 000 0102", "omar.khalil@example.com", "Heliopolis, Cairo")
           ("Nour El-Sayed", "+20 100 000 0103", "nour.elsayed@example.com", "Zamalek, Cairo")
           ("Karim Nabil", "+20 100 000 0104", "karim.nabil@example.com", "Nasr City, Cairo")
           ("Salma Farouk", "+20 100 000 0105", "salma.farouk@example.com", "Dokki, Giza")
           ("Youssef Adel", "+20 100 000 0106", "youssef.adel@example.com", "New Cairo") |]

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
    subtitle.Text <- sprintf "Your contacts, all in one place  ·  %d total contacts" sampleContacts.Length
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
    totalNumber.Text <- sprintf "%02d" sampleContacts.Length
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
    addButton.Click.Add(fun _ -> MessageBox.Show("Add contact will be available in a later phase.", "Contact Manager") |> ignore)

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
    pageSummary.Text <- sprintf "Showing %d of %d contacts" sampleContacts.Length sampleContacts.Length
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

        for name, phone, email, address in sampleContacts do
            let searchableValue = if phoneOption.Checked then phone else name
            if String.IsNullOrWhiteSpace(searchText)
               || searchableValue.Contains(searchText, StringComparison.CurrentCultureIgnoreCase) then
                contactsGrid.Rows.Add(name, phone, email, address, "View Details") |> ignore
                displayedCount <- displayedCount + 1

        pageSummary.Text <- sprintf "Showing %d of %d contacts" displayedCount sampleContacts.Length

    searchBox.TextChanged.Add(fun _ -> refreshContacts())
    nameOption.CheckedChanged.Add(fun _ -> refreshContacts())
    phoneOption.CheckedChanged.Add(fun _ -> refreshContacts())
    contactsGrid.CellContentClick.Add(fun eventArgs ->
        if eventArgs.ColumnIndex = actionColumn.Index && eventArgs.RowIndex >= 0 then
            MessageBox.Show("Contact details will be available in a later phase.", "Contact Manager") |> ignore)

    refreshContacts ()
    Application.Run(form)
    0