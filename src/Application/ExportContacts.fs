namespace ContactManager.Application

open System.IO
open ContactManager.Domain

/// FEATURE (bonus): Export contacts to CSV.
/// Pure CSV generation plus a safe file-save wrapper. No UI dependencies.
module ExportContacts =

    /// CSV-escape a single field: wrap in quotes when it contains a comma,
    /// quote, CR or LF; double any embedded quotes.
    let escapeField (value: string) : string =
        if value.Contains(",") || value.Contains("\"")
           || value.Contains("\n") || value.Contains("\r") then
            "\"" + value.Replace("\"", "\"\"") + "\""
        else
            value

    /// Build CSV text: header row "Name,Phone,Email" then one row per
    /// contact (already ordered by the caller, typically allContacts).
    /// An empty list produces a header-only file.
    let toCsv (contacts: Contact list) : string =
        let header = "Name,Phone,Email"
        let rows =
            contacts
            |> List.map (fun c ->
                [ escapeField c.Name
                  escapeField c.Phone
                  escapeField c.Email ]
                |> String.concat ",")
        String.concat "\r\n" (header :: rows)

    /// Write CSV text to disk. Returns Error with a readable message on
    /// any IO failure instead of throwing.
    let trySaveCsv (path: string) (csv: string) : Result<unit, string> =
        try
            File.WriteAllText(path, csv)
            Ok ()
        with e ->
            Error (sprintf "Could not write file '%s': %s" path e.Message)

    /// Export the whole store (name-ordered) to a CSV file.
    let exportStore (store: ContactStore) (path: string) : Result<unit, string> =
        trySaveCsv path (toCsv (ContactOperations.allContacts store))
