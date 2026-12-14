namespace ContactManager.Tests

open System
open System.IO
open Xunit
open ContactManager.Domain
open ContactManager.Application
open ContactManager.Infrastructure

module RepositoryTests =

    let private tempPath =
        Path.Combine(Path.GetTempPath(), $"contacts-test-{Guid.NewGuid()}.json")

    let private add name phone email (store: ContactStore) =
        match ContactOperations.tryAddContact store name phone email with
        | Ok (s, _) -> s
        | Error e -> failwithf "%A" e

    [<Fact>]
    let ``Save and load round-trips contacts`` () =
        try
            let store1 =
                ContactOperations.emptyStore
                |> add "Alice" "+1 555 123 4567" "a@x.com"
                |> add "Bob" "+1 555 999 0000" "b@x.com"
            ContactRepository.save store1 (Some tempPath)
            let loaded = ContactRepository.load (Some tempPath)
            Assert.Equal(2, Map.count loaded)
            let names = ContactOperations.allContacts loaded |> List.map (fun c -> c.Name) |> List.sort
            Assert.Equal<string list>(["Alice"; "Bob"], names)
        finally
            if File.Exists tempPath then File.Delete tempPath |> ignore

    [<Fact>]
    let ``Load missing file returns empty store`` () =
        let missing = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid()}.json")
        Assert.Equal(0, Map.count (ContactRepository.load (Some missing)))

    [<Fact>]
    let ``Load corrupt file returns empty store`` () =
        let corrupt = Path.Combine(Path.GetTempPath(), $"corrupt-{Guid.NewGuid()}.json")
        try
            File.WriteAllText(corrupt, "{not valid json!!!")
            Assert.Equal(0, Map.count (ContactRepository.load (Some corrupt)))
        finally
            if File.Exists corrupt then File.Delete corrupt |> ignore
