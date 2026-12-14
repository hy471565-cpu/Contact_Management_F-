namespace ContactManager.Tests

open Xunit
open ContactManager.Domain
open ContactManager.Application

module Member4Tests =

    [<Fact>]
    let ``PhoneNumber.tryCreate accepts valid and rejects invalid`` () =
        Assert.True(PhoneNumber.tryCreate "+1 (555) 123-4567" |> Result.isOk)
        Assert.True(PhoneNumber.tryCreate "12" |> Result.isError)
        Assert.True(PhoneNumber.tryCreate "abc-defg" |> Result.isError)

    [<Fact>]
    let ``PhoneNumber.normalize strips non-digits`` () =
        let p =
            match PhoneNumber.tryCreate "+1 (555) 123-4567" with
            | Ok p -> p
            | Error e -> failwith e
        Assert.Equal("15551234567", p.Digits)

    [<Fact>]
    let ``PhoneNumber.formatDisplay groups US-style numbers`` () =
        let p =
            match PhoneNumber.tryCreate "5551234567" with
            | Ok p -> p
            | Error e -> failwith e
        Assert.Equal("(555) 123-4567", PhoneNumber.formatDisplay p)
        // non-US lengths fall back to raw
        let q =
            match PhoneNumber.tryCreate "+44 20 7946 0958" with
            | Ok p -> p
            | Error e -> failwith e
        Assert.Equal("+44 20 7946 0958", PhoneNumber.formatDisplay q)

    [<Fact>]
    let ``searchByPhonePartial matches digit substrings`` () =
        let add name phone email store =
            match ContactOperations.tryAddContact store name phone email with
            | Ok (s, _) -> s
            | Error e -> failwithf "%A" e
        let store =
            ContactOperations.emptyStore
            |> add "Alice" "+1 (555) 123-4567" "a@x.com"
            |> add "Bob" "+1 (555) 999-0000" "b@x.com"
        Assert.Equal(1, ContactOperations.searchByPhonePartial store "555123" |> List.length)
        Assert.Equal(2, ContactOperations.searchByPhonePartial store "555" |> List.length)
        // too-short query returns nothing
        Assert.Empty(ContactOperations.searchByPhonePartial store "55")

    [<Fact>]
    let ``searchByPhone still requires exact digits`` () =
        let add name phone email store =
            match ContactOperations.tryAddContact store name phone email with
            | Ok (s, _) -> s
            | Error e -> failwithf "%A" e
        let store = add "Alice" "+1 (555) 123-4567" "a@x.com" ContactOperations.emptyStore
        Assert.Equal(1, ContactOperations.searchByPhone store "15551234567" |> List.length)
        Assert.Empty(ContactOperations.searchByPhone store "555123")
