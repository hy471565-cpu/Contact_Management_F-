namespace ContactManager.Infrastructure

open System
open System.IO
open System.Text.Json
open ContactManager.Models

/// Append-only JSON-lines audit trail for destructive operations.
/// One JSON object per line at %LocalAppData%\ContactManager\audit.log
/// (or a caller-supplied path for tests).
type AuditEntry = {
    Timestamp: DateTime
    Action: string
    ContactId: Guid
    ContactName: string
}

module AuditLog =

    let private defaultPath =
        Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ContactManager",
            "audit.log")

    let private toEntry (action: string) (c: Contact) : AuditEntry =
        { Timestamp = DateTime.UtcNow
          Action = action
          ContactId = c.Id
          ContactName = c.Name }

    let private appendLine (file: string) (entry: AuditEntry) : unit =
        let dir = Path.GetDirectoryName file
        if not (String.IsNullOrWhiteSpace dir) then
            Directory.CreateDirectory dir |> ignore
        let json = JsonSerializer.Serialize(entry)
        File.AppendAllText(file, json + Environment.NewLine)

    /// Log a single contact deletion.
    let logDelete (contact: Contact) (path: string option) : unit =
        appendLine (defaultArg path defaultPath) (toEntry "delete" contact)

    /// Log a batch deletion (one line per contact, action "delete-many").
    let logDeletes (contacts: Contact list) (path: string option) : unit =
        let file = defaultArg path defaultPath
        for c in contacts do
            appendLine file (toEntry "delete-many" c)
