namespace ContactManager.Tests

open Xunit
open ContactManager.Domain
open ContactManager.Application

module Member2Tests =

    let private add name phone email store =
        match ContactOperations.tryAddContact store name phone email with
        | Ok (s, _) -> s
        | Error e -> failwithf "%A" e

    [<Fact>]
    let ``Name longer than 100 chars is rejected with NameTooLong`` () =
        let longName = String.replicate 101 "a"
        match ContactOperations.tryAddContact ContactOperations.emptyStore longName "1234567" "a@b.co" with
        | Error NameTooLong -> ()
        | other -> failwithf "Expected NameTooLong, got %A" other

    [<Fact>]
    let ``Name with control characters is rejected`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore "Al\tice" "1234567" "a@b.co" with
        | Error InvalidName -> ()
        | other -> failwithf "Expected InvalidName, got %A" other

    [<Fact>]
    let ``Phone containing letters is rejected`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore "Alice" "call-me-555" "a@b.co" with
        | Error InvalidPhone -> ()
        | other -> failwithf "Expected InvalidPhone, got %A" other

    [<Fact>]
    let ``Email with consecutive dots is rejected`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore "Alice" "1234567" "a..b@example.com" with
        | Error InvalidEmail -> ()
        | other -> failwithf "Expected InvalidEmail, got %A" other

    [<Fact>]
    let ``Email with two at signs is rejected`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore "Alice" "1234567" "a@b@c.com" with
        | Error InvalidEmail -> ()
        | other -> failwithf "Expected InvalidEmail, got %A" other

    [<Fact>]
    let ``Email longer than 254 chars is rejected`` () =
        let longEmail = String.replicate 250 "a" + "@b.co"
        match ContactOperations.tryAddContact ContactOperations.emptyStore "Alice" "1234567" longEmail with
        | Error InvalidEmail -> ()
        | other -> failwithf "Expected InvalidEmail, got %A" other

    [<Fact>]
    let ``Added contact stores normalized (lowercase trimmed) email`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore "Alice" "1234567" "  Alice@Example.COM " with
        | Error e -> failwithf "%A" e
        | Ok (_, c) -> Assert.Equal("alice@example.com", c.Email)

    [<Fact>]
    let ``isDuplicateContact detects duplicates and respects excludeId`` () =
        let store =
            ContactOperations.emptyStore
            |> add "Alice Smith" "+1 555 123 4567" "a@x.com"
        Assert.True(ContactOperations.isDuplicateContact store "alice smith" "15551234567" None)
        Assert.False(ContactOperations.isDuplicateContact store "Alice Smith" "+1 555 999 0000" None)
        let id = (ContactOperations.allContacts store).Head.Id
        Assert.False(ContactOperations.isDuplicateContact store "alice smith" "15551234567" (Some id))
