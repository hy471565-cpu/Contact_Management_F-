namespace ContactManager.Infrastructure

open System
open System.IO
open System.Text.Json
open ContactManager.Domain
open ContactManager.Application

/// Persists the immutable ContactStore as a JSON array of contacts.
/// Pure load/save functions; the UI decides when to call them.
module ContactRepository =

    let private defaultPath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ContactManager",
            "contacts.json")

    let private jsonOptions =
        JsonSerializerOptions(
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            WriteIndented = true)

    /// Load contacts from disk into an immutable store.
    /// Returns an empty store when the file does not exist or is corrupt.
    let load (path: string option) : ContactStore =
        let file = defaultArg path defaultPath
        if not (File.Exists file) then
            ContactOperations.emptyStore
        else
            try
                let json = File.ReadAllText file
                let contacts = JsonSerializer.Deserialize<Contact list>(json, jsonOptions)
                if isNull (box contacts) then
                    ContactOperations.emptyStore
                else
                    List.fold
                        (fun (store: ContactStore) (c: Contact) -> Map.add c.Id c store)
                        ContactOperations.emptyStore
                        contacts
            with _ ->
                ContactOperations.emptyStore

    /// Save the store to disk as JSON. Creates the directory if needed.
    let save (store: ContactStore) (path: string option) : unit =
        let file = defaultArg path defaultPath
        let dir = Path.GetDirectoryName file
        if not (String.IsNullOrWhiteSpace dir) then
            Directory.CreateDirectory dir |> ignore
        let contacts = ContactOperations.allContacts store
        let json = JsonSerializer.Serialize(contacts, jsonOptions)
        File.WriteAllText(file, json)
