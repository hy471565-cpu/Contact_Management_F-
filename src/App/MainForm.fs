namespace ContactManager.App

open System
open System.Drawing
open System.Windows.Forms
open ContactManager.Domain
open ContactManager.Application
open ContactManager.Infrastructure

/// Main window. Holds the immutable ContactStore; every mutation goes through
/// ContactOperations (pure functions) and is persisted via ContactRepository.
type MainForm() =
    inherit Form()

    // ---- State -------------------------------------------------------------
    let mutable store = ContactRepository.load None
    let mutable currentFilter : (ContactStore -> Contact list) = fun s -> ContactOperations.allContacts s

    // ---- Controls ----------------------------------------------------------
    let nameBox = TextBox(PlaceholderText = "Name", Width = 180)
    let phoneBox = TextBox(PlaceholderText = "Phone", Width = 140)
    let emailBox = TextBox(PlaceholderText = "Email", Width = 200)
    let searchBox = TextBox(PlaceholderText = "Search...", Width = 180)

    let grid = DataGridView(
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AllowUserToDeleteRows = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill)

    let statusLabel = Label(Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoSize = false)

    // ---- Helpers ------------------------------------------------------------
    let setStatus (msg: string) = statusLabel.Text <- msg

    let clearFields () =
        nameBox.Text <- ""; phoneBox.Text <- ""; emailBox.Text <- ""

    let describeError (e: ContactError) : string =
        match e with
        | EmptyName -> "Name is required."
        | InvalidName -> "Name must be at least 2 characters."
        | InvalidPhone -> "Phone must contain 7-15 digits."
        | InvalidEmail -> "Enter a valid email address."
        | DuplicateContact -> "A contact with the same name and phone already exists."
        | ContactNotFound _ -> "Contact not found."
        | NoContactSelected -> "Please select a contact first."

    let selectedContactId () : ContactId option =
        if grid.SelectedRows.Count > 0 then
            match Guid.TryParse(string grid.SelectedRows.[0].Cells.["Id"].Value) with
            | true, id -> Some id
            | _ -> None
        else
            None

    let refreshGrid () =
        let rows = currentFilter store
        grid.Rows.Clear()
        for c in rows do
            grid.Rows.Add(c.Id.ToString(), c.Name, c.Phone, c.Email) |> ignore
        if rows.IsEmpty then setStatus "No contacts to display."

    let doSearch (filter: ContactStore -> Contact list) =
        currentFilter <- filter
        refreshGrid()
        setStatus $"Found {grid.Rows.Count} contact(s)."

    let showAll () =
        currentFilter <- fun s -> ContactOperations.allContacts s
        refreshGrid()
        setStatus $"Showing all {grid.Rows.Count} contact(s)."

    // ---- Feature handlers ---------------------------------------------------
    let addContact () =
        match ContactOperations.tryAddContact store nameBox.Text phoneBox.Text emailBox.Text with
        | Error e ->
            MessageBox.Show(describeError e, "Add Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
        | Ok (newStore, _) ->
            store <- newStore
            ContactRepository.save store None
            clearFields()
            refreshGrid()
            setStatus "Contact added."

    let editContact () =
        match selectedContactId () with
        | None ->
            MessageBox.Show("Please select a contact to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        | Some id ->
            match ContactOperations.tryFindContact store id with
            | None -> setStatus "Contact not found."
            | Some existing ->
                nameBox.Text <- existing.Name
                phoneBox.Text <- existing.Phone
                emailBox.Text <- existing.Email
                match ContactOperations.tryUpdateContact store id nameBox.Text phoneBox.Text emailBox.Text with
                | Error e ->
                    MessageBox.Show(describeError e, "Edit Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
                | Ok (newStore, _) ->
                    store <- newStore
                    ContactRepository.save store None
                    refreshGrid()
                    setStatus "Contact updated."
                    MessageBox.Show("Contact updated.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore

    let deleteContact () =
        match selectedContactId () with
        | None ->
            MessageBox.Show("Please select a contact to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        | Some id ->
            let answer =
                MessageBox.Show("Delete the selected contact?", "Confirm Delete",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            if answer = DialogResult.Yes then
                match ContactOperations.tryDeleteContact store id with
                | Error e ->
                    MessageBox.Show(describeError e, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
                | Ok newStore ->
                    store <- newStore
                    ContactRepository.save store None
                    clearFields()
                    refreshGrid()
                    setStatus "Contact deleted."

    // ---- Buttons ------------------------------------------------------------
    let mkButton (text: string) (onClick: obj -> EventArgs -> unit) =
        let b = Button(Text = text, AutoSize = true, Padding = Padding(8, 4, 8, 4))
        b.Click.AddHandler(EventHandler(fun s e -> onClick s e))
        b

    let addButton = mkButton "Add" (fun _ _ -> addContact ())
    let searchNameButton = mkButton "Search by Name" (fun _ _ -> doSearch (fun s -> ContactOperations.searchByName s searchBox.Text))
    let searchPhoneButton = mkButton "Search by Phone" (fun _ _ -> doSearch (fun s -> ContactOperations.searchByPhone s searchBox.Text))
    let showAllButton = mkButton "Show All" (fun _ _ -> showAll ())
    let editButton = mkButton "Edit" (fun _ _ -> editContact ())
    let deleteButton = mkButton "Delete" (fun _ _ -> deleteContact ())
    let clearButton = mkButton "Clear Fields" (fun _ _ -> clearFields ())

    // ---- Layout (runs once, called by Program before Application.Run) -------
    member x.Initialize() =
        x.Text <- "Contact Manager"
        x.Width <- 900
        x.Height <- 560
        x.StartPosition <- FormStartPosition.CenterScreen

        let top = FlowLayoutPanel(Dock = DockStyle.Top, Height = 100, Padding = Padding(8), WrapContents = false)
        top.Controls.Add(Label(Text = "Name:", AutoSize = true, Padding = Padding(0, 8, 0, 0)))
        top.Controls.Add(nameBox)
        top.Controls.Add(Label(Text = "Phone:", AutoSize = true, Padding = Padding(0, 8, 0, 0)))
        top.Controls.Add(phoneBox)
        top.Controls.Add(Label(Text = "Email:", AutoSize = true, Padding = Padding(0, 8, 0, 0)))
        top.Controls.Add(emailBox)

        let bottom = FlowLayoutPanel(Dock = DockStyle.Bottom, Height = 90, Padding = Padding(8), WrapContents = true)
        bottom.Controls.Add(addButton)
        bottom.Controls.Add(Label(Text = "|", AutoSize = true))
        bottom.Controls.Add(searchBox)
        bottom.Controls.Add(searchNameButton)
        bottom.Controls.Add(searchPhoneButton)
        bottom.Controls.Add(showAllButton)
        bottom.Controls.Add(Label(Text = "|", AutoSize = true))
        bottom.Controls.Add(editButton)
        bottom.Controls.Add(deleteButton)
        bottom.Controls.Add(clearButton)

        let statusBar = Panel(Dock = DockStyle.Bottom, Height = 26)
        statusBar.Controls.Add(statusLabel)

        x.Controls.Add(grid)
        x.Controls.Add(bottom)
        x.Controls.Add(top)
        x.Controls.Add(statusBar)

        grid.Columns.Add("Id", "Id") |> ignore
        grid.Columns.Add("Name", "Name") |> ignore
        grid.Columns.Add("Phone", "Phone") |> ignore
        grid.Columns.Add("Email", "Email") |> ignore
        grid.Columns.Item("Id").Visible <- false

        refreshGrid()
        setStatus $"Loaded {ContactOperations.allContacts store |> List.length} contact(s)."
