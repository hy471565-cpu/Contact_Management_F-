namespace ContactManager.Application

open System.IO
open ContactManager.Domain

/// A single rejected CSV row, kept for reporting to the user.
type ImportRejection = {
    Line: int
    Reason: string
    Raw: string
}

/// Outcome of an import: the NEW immutable store plus a summary.
type ImportResult = {
    Store: ContactStore
    Imported: int
    Rejected: int
    Rejections: ImportRejection list
}

/// FEATURE (bonus): Import contacts from CSV.
/// Parsing and validation are pure; file reading is isolated in
/// tryImportFile. Validation and duplicate detection reuse
/// AddContact.tryAddContact so rules are never duplicated.
module ImportContacts =

    /// Parse CSV text into rows of fields.
    /// Handles quoted fields containing commas, doubled quotes (""),
    /// CRLF and LF line endings, and a leading BOM. An unterminated
    /// quote never crashes - the rest of the file becomes one field.
    let parseCsv (text: string) : string list list =
        let text =
            // Char comparison is ordinal - String.StartsWith would use the
            // current culture and treat U+FEFF as ignorable (always true).
            if text.Length > 0 && text.[0] = '\uFEFF' then text.Substring(1) else text
        let rows = ResizeArray<string list>()
        let row = ResizeArray<string>()
        let field = System.Text.StringBuilder()
        let mutable inQuotes = false
        let mutable i = 0
        let n = text.Length
        let flushField () =
            row.Add(field.ToString())
            field.Clear() |> ignore
        let flushRow () =
            flushField()
            rows.Add(List.ofSeq row)
            row.Clear()
        while i < n do
            let c = text.[i]
            if inQuotes then
                if c = '"' then
                    if i + 1 < n && text.[i + 1] = '"' then
                        field.Append('"') |> ignore
                        i <- i + 2
                    else
                        inQuotes <- false
                        i <- i + 1
                else
                    field.Append(c) |> ignore
                    i <- i + 1
            else
                match c with
                | '"' -> inQuotes <- true; i <- i + 1
                | ',' -> flushField(); i <- i + 1
                | '\r' ->
                    if i + 1 < n && text.[i + 1] = '\n' then i <- i + 2
                    else i <- i + 1
                    flushRow()
                | '\n' -> flushRow(); i <- i + 1
                | _ -> field.Append(c) |> ignore; i <- i + 1
        if field.Length > 0 || row.Count > 0 then flushRow()
        List.ofSeq rows

    /// True when the first row is a "Name,Phone,Email" header (any case).
    let private isHeaderRow (fields: string list) : bool =
        match fields with
        | [a; b; c] ->
            let norm (s: string) = s.Trim().ToLowerInvariant()
            norm a = "name" && norm b = "phone" && norm c = "email"
        | _ -> false

    /// Human-readable reason for a ContactError (mirrors the UI wording).
    let private reasonOf (e: ContactError) : string =
        match e with
        | EmptyName -> "Name is required."
        | NameTooLong -> "Name must be 100 characters or fewer."
        | InvalidName -> "Name must be 2-100 characters without control characters."
        | InvalidPhone -> "Phone must contain 7-15 digits and no letters."
        | InvalidEmail -> "Enter a valid email address."
        | DuplicateContact -> "Duplicate contact (same name and phone)."
        | ContactNotFound _ -> "Contact not found."
        | NoContactSelected -> "Please select a contact first."

    /// Import CSV text into the store, immably.
    /// Skips an optional header row; every other row must have exactly
    /// 3 fields (Name, Phone, Email). Invalid or duplicate rows are
    /// rejected with a reason; the store only ever grows by valid rows.
    let importCsv (store: ContactStore) (csv: string) : ImportResult =
        let rows = parseCsv csv
        let headerSkipped, dataRows =
            match rows with
            | h :: rest when isHeaderRow h -> true, rest
            | _ -> false, rows
        let lineOffset = if headerSkipped then 2 else 1
        let mutable acc = store
        let mutable imported = 0
        let mutable rejections = []
        for i in 0 .. dataRows.Length - 1 do
            let fields = dataRows.[i]
            let line = lineOffset + i
            let raw = String.concat "," fields
            match fields with
            | [name; phone; email] ->
                match AddContact.tryAddContact acc name phone email with
                | Ok (newStore, _) ->
                    acc <- newStore
                    imported <- imported + 1
                | Error e ->
                    rejections <-
                        { Line = line; Reason = reasonOf e; Raw = raw } :: rejections
            | _ ->
                rejections <-
                    { Line = line
                      Reason = "Malformed row: expected 3 columns (Name, Phone, Email)."
                      Raw = raw } :: rejections
        {
            Store = acc
            Imported = imported
            Rejected = List.length rejections
            Rejections = List.rev rejections
        }

    /// Read a CSV file and import it. IO errors return Error, never throw.
    let tryImportFile (store: ContactStore) (path: string) : Result<ImportResult, string> =
        try
            Ok (importCsv store (File.ReadAllText path))
        with e ->
            Error (sprintf "Could not read file '%s': %s" path e.Message)
