namespace ContactManager.UI

open System
open System.Drawing
open System.Windows.Forms
open ContactManager.Models
open ContactManager.Services
open ContactManager.Infrastructure

/// Main window. Holds the immutable ContactStore; every mutation goes through
/// ContactOperations (pure functions) and is persisted via ContactRepository.
type MainForm() =
    inherit Form()

    // ---- State -------------------------------------------------------------
    let mutable store = ContactRepository.load None
    let mutable currentFilter : (ContactStore -> Contact list) = fun s -> ShowAllContacts.showAllContacts s
    let mutable editMode = EditMode.Browsing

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

    let emptyState =
        Label(Dock = DockStyle.Fill,
              TextAlign = ContentAlignment.MiddleCenter,
              Text = "No contacts found.",
              ForeColor = Color.Gray,
              Visible = false)

    let gridPanel = Panel(Dock = DockStyle.Fill)

    let statusLabel = Label(Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft, AutoSize = false)

    // Buttons whose text/visibility is toggled by edit mode must be fields so
    // member methods can reach them.
    let addButton = Button(AutoSize = true, Padding = Padding(8, 4, 8, 4))
    let cancelButton = Button(Text = "Cancel", AutoSize = true, Padding = Padding(8, 4, 8, 4), Visible = false)

    // ---- Pure-ish helpers (no button references) ----------------------------
    let setStatus (msg: string) = statusLabel.Text <- msg

    let describeError (e: ContactError) : string =
        match e with
        | EmptyName -> "Name is required."
        | NameTooLong -> "Name must be 100 characters or fewer."
        | InvalidName -> "Name must be 2-100 characters without control characters."
        | InvalidPhone -> "Phone must contain 7-15 digits and no letters."
        | InvalidEmail -> "Enter a valid email address."
        | DuplicateContact -> "A contact with the same name and phone already exists."
        | ContactNotFound _ -> "Contact not found."
        | NoContactSelected -> "Please select a contact first."

    let clearFields () =
        nameBox.Text <- ""; phoneBox.Text <- ""; emailBox.Text <- ""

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
        emptyState.Visible <- rows.IsEmpty
        if rows.IsEmpty then setStatus "No contacts to display."

    let doSearch (filter: ContactStore -> Contact list) =
        currentFilter <- filter
        refreshGrid()
        setStatus $"Found {grid.Rows.Count} contact(s)."

    let showAll () =
        currentFilter <- fun s -> ShowAllContacts.showAllContacts s
        refreshGrid()
        setStatus $"Showing all {grid.Rows.Count} contact(s)."

    // ---- Feature handlers (members: may reference each other) ---------------
    member private x.ExitEditMode() =
        editMode <- EditMode.endEdit ()
        addButton.Text <- "Add"
        cancelButton.Visible <- false

    member private x.EnterEditMode(id: ContactId, existing: Contact) =
        editMode <- EditMode.beginEdit id
        nameBox.Text <- existing.Name
        phoneBox.Text <- existing.Phone
        emailBox.Text <- existing.Email
        addButton.Text <- "Save"
        cancelButton.Visible <- true
        setStatus $"Editing: {existing.Name}"

    member private x.CancelEdit() =
        match EditMode.targetId editMode with
        | Some id ->
            match ContactOperations.tryFindContact store id with
            | Some c ->
                nameBox.Text <- c.Name
                phoneBox.Text <- c.Phone
                emailBox.Text <- c.Email
            | None -> clearFields ()
        | None -> clearFields ()
        x.ExitEditMode()
        setStatus "Edit cancelled."

    member private x.SaveContact() =
        match EditMode.targetId editMode with
        | Some id when EditMode.isEditing editMode ->
            match EditContact.tryUpdateContact store id nameBox.Text phoneBox.Text emailBox.Text with
            | Error e ->
                MessageBox.Show(describeError e, "Save Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
            | Ok (newStore, _) ->
                store <- newStore
                ContactRepository.save store None
                x.ExitEditMode()
                // Reset the filter so an edited contact is not hidden if its
                // fields no longer match the previous search.
                currentFilter <- fun s -> ShowAllContacts.showAllContacts s
                refreshGrid()
                setStatus "Contact updated."
        | _ ->
            match AddContact.tryAddContact store nameBox.Text phoneBox.Text emailBox.Text with
            | Error e ->
                MessageBox.Show(describeError e, "Add Contact", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
            | Ok (newStore, _) ->
                store <- newStore
                ContactRepository.save store None
                clearFields()
                // Reset the filter so the newly added contact is always visible.
                currentFilter <- fun s -> ShowAllContacts.showAllContacts s
                refreshGrid()
                setStatus "Contact added."

    member private x.EditContact() =
        match selectedContactId () with
        | None ->
            MessageBox.Show("Please select a contact to edit.", "Edit", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        | Some id ->
            match ContactOperations.tryFindContact store id with
            | None -> setStatus "Contact not found."
            | Some existing -> x.EnterEditMode(id, existing)

    member private x.DeleteContact() =
        match selectedContactId () with
        | None ->
            MessageBox.Show("Please select a contact to delete.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information) |> ignore
        | Some id ->
            let answer =
                MessageBox.Show("Delete the selected contact?", "Confirm Delete",
                                MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            if answer = DialogResult.Yes then
                match DeleteContact.tryDeleteContact store id with
                | Error e ->
                    MessageBox.Show(describeError e, "Delete", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
                | Ok newStore ->
                    store <- newStore
                    ContactRepository.save store None
                    if EditMode.targetId editMode = Some id then x.ExitEditMode ()
                    clearFields()
                    refreshGrid()
                    setStatus "Contact deleted."

    member private x.ExportCsv() =
        let dlg = SaveFileDialog(
            Filter = "CSV files (*.csv)|*.csv",
            FileName = "contacts.csv",
            AddExtension = true,
            DefaultExt = "csv",
            Title = "Export contacts to CSV")
        if dlg.ShowDialog() = DialogResult.OK then
            match ExportContacts.exportStore store dlg.FileName with
            | Ok () -> setStatus $"Exported contacts to {dlg.FileName}"
            | Error msg ->
                MessageBox.Show(msg, "Export CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

    member private x.ImportCsv() =
        let dlg = OpenFileDialog(
            Filter = "CSV files (*.csv)|*.csv",
            CheckFileExists = true,
            Title = "Import contacts from CSV")
        if dlg.ShowDialog() = DialogResult.OK then
            match ImportContacts.tryImportFile store dlg.FileName with
            | Error msg ->
                MessageBox.Show(msg, "Import CSV", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore
            | Ok result ->
                if result.Imported > 0 then
                    store <- result.Store
                    ContactRepository.save store None
                    // Reset the filter so imported contacts are always visible.
                    currentFilter <- fun s -> ShowAllContacts.showAllContacts s
                    refreshGrid()
                let reasons =
                    result.Rejections
                    |> List.truncate 10
                    |> List.map (fun r -> $"Line {r.Line}: {r.Reason}")
                    |> String.concat "\n"
                let summary =
                    $"Imported {result.Imported} contact(s); rejected {result.Rejected}."
                let body = if String.IsNullOrWhiteSpace reasons then summary else summary + "\n\n" + reasons
                MessageBox.Show(body, "Import CSV", MessageBoxButtons.OK,
                                if result.Rejected > 0 then MessageBoxIcon.Warning else MessageBoxIcon.Information) |> ignore
                setStatus summary

    // ---- Layout (runs once, called by Program before Application.Run) -------
    member x.Initialize() =
        x.Text <- "Contact Manager"
        x.Width <- 900
        x.Height <- 560
        x.MinimumSize <- Drawing.Size(700, 420)
        x.StartPosition <- FormStartPosition.CenterScreen
        x.KeyPreview <- true

        let mkButton (text: string) (onClick: obj -> EventArgs -> unit) =
            let b = Button(Text = text, AutoSize = true, Padding = Padding(8, 4, 8, 4))
            b.Click.AddHandler(EventHandler(fun s e -> onClick s e))
            b

        addButton.Text <- "Add"
        addButton.Click.AddHandler(EventHandler(fun _ _ -> x.SaveContact()))
        cancelButton.Click.AddHandler(EventHandler(fun _ _ -> x.CancelEdit()))

        let searchNameButton = mkButton "Search by Name" (fun _ _ -> doSearch (fun s -> SearchByName.searchByName s searchBox.Text))
        let searchPhoneButton = mkButton "Search by Phone" (fun _ _ -> doSearch (fun s -> SearchByPhone.searchByPhonePartial s searchBox.Text))
        let searchAllButton = mkButton "Search All" (fun _ _ -> doSearch (fun s -> SearchAll.searchAll s searchBox.Text))
        let showAllButton = mkButton "Show All" (fun _ _ -> showAll ())
        let editButton = mkButton "Edit" (fun _ _ -> x.EditContact ())
        let deleteButton = mkButton "Delete" (fun _ _ -> x.DeleteContact ())
        let clearButton = mkButton "Clear Fields" (fun _ _ -> clearFields ())
        let exportButton = mkButton "Export CSV" (fun _ _ -> x.ExportCsv ())
        let importButton = mkButton "Import CSV" (fun _ _ -> x.ImportCsv ())

        let top = FlowLayoutPanel(Dock = DockStyle.Top, Height = 100, Padding = Padding(8), WrapContents = false)
        top.Controls.Add(Label(Text = "Name:", AutoSize = true, Padding = Padding(0, 8, 0, 0)))
        top.Controls.Add(nameBox)
        top.Controls.Add(Label(Text = "Phone:", AutoSize = true, Padding = Padding(0, 8, 0, 0)))
        top.Controls.Add(phoneBox)
        top.Controls.Add(Label(Text = "Email:", AutoSize = true, Padding = Padding(0, 8, 0, 0)))
        top.Controls.Add(emailBox)

        let bottom = FlowLayoutPanel(Dock = DockStyle.Bottom, Height = 90, Padding = Padding(8), WrapContents = true)
        bottom.Controls.Add(addButton)
        bottom.Controls.Add(cancelButton)
        bottom.Controls.Add(Label(Text = "|", AutoSize = true))
        bottom.Controls.Add(searchBox)
        bottom.Controls.Add(searchNameButton)
        bottom.Controls.Add(searchPhoneButton)
        bottom.Controls.Add(searchAllButton)
        bottom.Controls.Add(showAllButton)
        bottom.Controls.Add(Label(Text = "|", AutoSize = true))
        bottom.Controls.Add(editButton)
        bottom.Controls.Add(deleteButton)
        bottom.Controls.Add(clearButton)
        bottom.Controls.Add(Label(Text = "|", AutoSize = true))
        bottom.Controls.Add(exportButton)
        bottom.Controls.Add(importButton)

        let statusBar = Panel(Dock = DockStyle.Bottom, Height = 26)
        statusBar.Controls.Add(statusLabel)

        // gridPanel hosts the grid with the empty-state label overlaid on top.
        gridPanel.Controls.Add(grid)
        gridPanel.Controls.Add(emptyState)

        x.Controls.Add(gridPanel)
        x.Controls.Add(bottom)
        x.Controls.Add(top)
        x.Controls.Add(statusBar)

        grid.Columns.Add("Id", "Id") |> ignore
        grid.Columns.Add("Name", "Name") |> ignore
        grid.Columns.Add("Phone", "Phone") |> ignore
        grid.Columns.Add("Email", "Email") |> ignore
        grid.Columns.Item("Id").Visible <- false

        // ---- Keyboard shortcuts (Member 7) ----------------------------------
        // Enter in an input box saves/adds; Enter in search box searches by name.
        let wireEnter (box': TextBox) (action: unit -> unit) =
            box'.KeyDown.AddHandler(KeyEventHandler(fun _ e ->
                if e.KeyCode = Keys.Enter then action ()))
        wireEnter nameBox (fun () -> x.SaveContact ())
        wireEnter phoneBox (fun () -> x.SaveContact ())
        wireEnter emailBox (fun () -> x.SaveContact ())
        wireEnter searchBox (fun () -> doSearch (fun s -> SearchByName.searchByName s searchBox.Text))

        // F5 = Show All (form-level, KeyPreview enabled).
        x.KeyDown.AddHandler(KeyEventHandler(fun _ e ->
            if e.KeyCode = Keys.F5 then showAll ()))

        // Delete key deletes the selected contact (only when the grid has focus
        // so it does not interfere with text editing).
        grid.KeyDown.AddHandler(KeyEventHandler(fun _ e ->
            if e.KeyCode = Keys.Delete then x.DeleteContact ()))

        // Double-click a row loads it into the fields (enters edit mode).
        grid.CellDoubleClick.AddHandler(DataGridViewCellEventHandler(fun _ _ -> x.EditContact ()))

        refreshGrid()
        setStatus $"Loaded {ShowAllContacts.showAllContacts store |> List.length} contact(s)."
