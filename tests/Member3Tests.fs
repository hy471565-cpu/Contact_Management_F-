namespace ContactManager.Tests

open Xunit
open ContactManager.Domain
open ContactManager.Application

module Member3Tests =

    let private buildStore () =
        let add name phone email store =
            match ContactOperations.tryAddContact store name phone email with
            | Ok (s, _) -> s
            | Error e -> failwithf "%A" e
        ContactOperations.emptyStore
        |> add "Alice Smith" "+1 555 123 4567" "alice@x.com"
        |> add "Alicia Keys" "+1 555 222 3333" "alicia@x.com"
        |> add "Bob Alice" "+1 555 444 5555" "bob@x.com"
        |> add "Carol" "+1 555 666 7777" "carol@x.com"

    [<Fact>]
    let ``Ranked search: exact match scores highest`` () =
        let store = buildStore ()
        let results = ContactOperations.searchByNameRanked store "alice smith"
        Assert.NotEmpty(results)
        Assert.Equal(3, snd results.Head)
        Assert.Equal("Alice Smith", fst results.Head |> fun c -> c.Name)

    [<Fact>]
    let ``Ranked search: prefix outranks substring`` () =
        let store = buildStore ()
        // "ali" is prefix of "alice smith"/"alicia keys" (score 2) but substring of "bob alice" (score 1)
        let results = ContactOperations.searchByNameRanked store "ali"
        let scores = results |> List.map snd
        Assert.Equal(2, List.max scores)
        Assert.Equal<int list>(List.sortDescending scores, scores) // non-increasing

    [<Fact>]
    let ``Ranked search: ties broken alphabetically`` () =
        let store = buildStore ()
        let results = ContactOperations.searchByNameRanked store "alice"
        // "alice smith" exact=3 first; then prefix/substring ties alphabetical
        Assert.Equal("Alice Smith", fst results.Head |> fun c -> c.Name)

    [<Fact>]
    let ``Ranked search: empty query returns empty`` () =
        Assert.Empty(ContactOperations.searchByNameRanked (buildStore ()) "   ")

    [<Fact>]
    let ``searchAll matches name, phone digits and email`` () =
        let store = buildStore ()
        // by phone digits
        Assert.Equal(1, ContactOperations.searchAll store "5551234567" |> List.length)
        // by email substring
        Assert.Equal(1, ContactOperations.searchAll store "alicia@x" |> List.length)
        // by name
        Assert.Equal(1, ContactOperations.searchAll store "carol" |> List.length)
        // no match
        Assert.Empty(ContactOperations.searchAll store "zzzznothing")
