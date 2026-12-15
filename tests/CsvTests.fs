namespace ContactManager.Tests

open System
open System.IO
open Xunit
open ContactManager.Domain
open ContactManager.Application

module CsvTests =

    let private add name phone email (store: ContactStore) =
        match AddContact.tryAddContact store name phone email with
        | Ok (s, _) -> s
        | Error e -> failwithf "%A" e

    // ---------- Export ----------

    [<Fact>]
    let ``export produces header and rows`` () =
        let store =
            ContactOperations.emptyStore
            |> add "Alice Smith" "+1 555 123 4567" "alice@x.com"
        let csv = ExportContacts.toCsv (ContactOperations.allContacts store)
        let lines = csv.Split("\r\n", StringSplitOptions.None)
        Assert.Equal("Name,Phone,Email", lines.[0])
        Assert.Equal(2, lines.Length)
        Assert.Contains("Alice Smith", lines.[1])
        Assert.Contains("alice@x.com", lines.[1])

    [<Fact>]
    let ``export empty store produces header only`` () =
        let csv = ExportContacts.toCsv []
        Assert.Equal("Name,Phone,Email", csv)

    [<Fact>]
    let ``export escapes commas and quotes`` () =
        let c = { Id = Guid.NewGuid(); Name = "Doe, John \"JD\""; Phone = "+1 555 000 1111"; Email = "jd@x.com" }
        let csv = ExportContacts.toCsv [c]
        Assert.Contains("\"Doe, John \"\"JD\"\"\"", csv)

    [<Fact>]
    let ``exportStore writes file and round-trips`` () =
        let path = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() + ".csv")
        try
            let store = add "Bob" "+1 555 222 3333" "bob@x.com" ContactOperations.emptyStore
            match ExportContacts.exportStore store path with
            | Error e -> failwith e
            | Ok () -> ()
            let text = File.ReadAllText path
            Assert.StartsWith("Name,Phone,Email", text)
            Assert.Contains("Bob", text)
        finally
            if File.Exists path then File.Delete path

    [<Fact>]
    let ``exportStore returns Error on bad path`` () =
        let store = add "Bob" "+1 555 222 3333" "bob@x.com" ContactOperations.emptyStore
        let result = ExportContacts.exportStore store "Z:\\nonexistent-dir-xyz\\out.csv"
        Assert.True(result |> Result.isError)

    // ---------- Import ----------

    [<Fact>]
    let ``import valid csv with header`` () =
        let csv = "Name,Phone,Email\nAlice Smith,+1 555 123 4567,alice@x.com\nBob Jones,5552223333,bob@x.com\n"
        let result = ImportContacts.importCsv ContactOperations.emptyStore csv
        Assert.Equal(2, result.Imported)
        Assert.Equal(0, result.Rejected)
        Assert.Equal(2, ContactOperations.allContacts result.Store |> List.length)

    [<Fact>]
    let ``import without header`` () =
        let csv = "Alice Smith,+1 555 123 4567,alice@x.com\n"
        let result = ImportContacts.importCsv ContactOperations.emptyStore csv
        Assert.Equal(1, result.Imported)

    [<Fact>]
    let ``import rejects invalid rows with reasons`` () =
        let csv =
            "Name,Phone,Email\n" +
            "Good Person,+1 555 123 4567,good@x.com\n" +
            ",+1 555 999 0000,bad@x.com\n" +                  // empty name
            "Bad Phone,12,bad@x.com\n" +                      // phone too short
            "Bad Email,+1 555 111 2222,not-an-email\n" +      // bad email
            "Only,Two\n"                                      // malformed
        let result = ImportContacts.importCsv ContactOperations.emptyStore csv
        Assert.Equal(1, result.Imported)
        Assert.Equal(4, result.Rejected)
        Assert.Equal(4, result.Rejections.Length)
        Assert.All(result.Rejections, fun r -> Assert.False(String.IsNullOrWhiteSpace r.Reason))

    [<Fact>]
    let ``import rejects duplicates against store and within file`` () =
        let store = add "Alice Smith" "+1 555 123 4567" "alice@x.com" ContactOperations.emptyStore
        let csv =
            "Name,Phone,Email\n" +
            "Alice Smith,15551234567,other@x.com\n" +        // dup of existing
            "Bob,+1 555 000 1111,b@x.com\n" +
            "Bob,1-555-000-1111,b2@x.com\n"                    // dup within file (same digits)
        let result = ImportContacts.importCsv store csv
        Assert.Equal(1, result.Imported)
        Assert.Equal(2, result.Rejected)
        Assert.Equal(2, ContactOperations.allContacts result.Store |> List.length)

    [<Fact>]
    let ``import empty file yields zero counts`` () =
        let result = ImportContacts.importCsv ContactOperations.emptyStore ""
        Assert.Equal(0, result.Imported)
        Assert.Equal(0, result.Rejected)
        Assert.Empty(result.Rejections)

    [<Fact>]
    let ``import header only yields zero counts`` () =
        let result = ImportContacts.importCsv ContactOperations.emptyStore "Name,Phone,Email\n"
        Assert.Equal(0, result.Imported)
        Assert.Equal(0, result.Rejected)

    [<Fact>]
    let ``import handles quoted commas and quotes`` () =
        let csv = "Name,Phone,Email\n\"Doe, John\",\"+1 (555) 000-1111\",jd@x.com\n"
        let result = ImportContacts.importCsv ContactOperations.emptyStore csv
        Assert.Equal(1, result.Imported)
        let c = (ContactOperations.allContacts result.Store).[0]
        Assert.Equal("Doe, John", c.Name)

    [<Fact>]
    let ``import into existing store preserves old contacts`` () =
        let store = add "Existing" "+1 555 777 8888" "e@x.com" ContactOperations.emptyStore
        let result = ImportContacts.importCsv store "New Person,+1 555 123 4567,new@x.com\n"
        Assert.Equal(2, ContactOperations.allContacts result.Store |> List.length)

    [<Fact>]
    let ``tryImportFile returns Error for missing file`` () =
        let result = ImportContacts.tryImportFile ContactOperations.emptyStore "Z:\\nope\\missing.csv"
        Assert.True(result |> Result.isError)

    [<Fact>]
    let ``parseCsv handles CRLF and embedded newlines in quotes`` () =
        let rows = ImportContacts.parseCsv "a,b\r\n\"x\ny\",z\n"
        Assert.Equal(2, rows.Length)
        Assert.True(rows.[0] = ["a"; "b"])
        Assert.True(rows.[1] = ["x\ny"; "z"])
