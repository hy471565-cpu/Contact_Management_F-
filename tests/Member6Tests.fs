namespace ContactManager.Tests

open System
open System.IO
open Xunit
open ContactManager.Domain
open ContactManager.Application
open ContactManager.Infrastructure

module Member6Tests =

    let private add name phone email store =
        match ContactOperations.tryAddContact store name phone email with
        | Ok (s, _) -> s
        | Error e -> failwithf "%A" e

    [<Fact>]
    let ``tryDeleteContacts removes existing and reports missing`` () =
        let store =
            ContactOperations.emptyStore
            |> add "Alice" "+1 555 123 4567" "a@x.com"
            |> add "Bob" "+1 555 999 0000" "b@x.com"
            |> add "Carol" "+1 555 111 2222" "c@x.com"
        let ids = ContactOperations.allContacts store |> List.map (fun c -> c.Id)
        let missingId = Guid.NewGuid()
        let newStore, deleted, missing =
            ContactOperations.tryDeleteContacts store (ids.[0] :: ids.[1] :: [missingId])
        Assert.Equal(1, Map.count newStore)
        Assert.Equal<Guid list>(List.sort [ids.[0]; ids.[1]], List.sort deleted)
        Assert.Equal<Guid list>([missingId], missing)
        // original store untouched
        Assert.Equal(3, Map.count store)

    [<Fact>]
    let ``AuditLog writes JSON-lines entries`` () =
        let path = Path.Combine(Path.GetTempPath(), $"audit-{Guid.NewGuid()}.log")
        try
            let store = add "Alice" "+1 555 123 4567" "a@x.com" ContactOperations.emptyStore
            let c = (ContactOperations.allContacts store).Head
            AuditLog.logDelete c (Some path)
            AuditLog.logDeletes [c] (Some path)
            let lines = File.ReadAllLines path
            Assert.Equal(2, lines.Length)
            Assert.Contains("\"delete\"", lines.[0])
            Assert.Contains("\"delete-many\"", lines.[1])
            Assert.Contains("Alice", lines.[0])
        finally
            if File.Exists path then File.Delete path |> ignore
