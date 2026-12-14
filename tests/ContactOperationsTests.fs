namespace ContactManager.Tests

open Xunit
open ContactManager.Domain
open ContactManager.Application

module ContactOperationsTests =

    let private validName = "Alice Smith"
    let private validPhone = "+1 (555) 123-4567"
    let private validEmail = "alice@example.com"

    [<Fact>]
    let ``Add valid contact returns new store containing it`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
        | Error e -> failwithf "Expected Ok, got %A" e
        | Ok (store, contact) ->
            Assert.Equal(1, store |> Map.count)
            Assert.Equal(contact.Name, validName)
            Assert.Equal(contact.Phone, validPhone)
            Assert.Equal(contact.Email, validEmail)
            Assert.True(Map.containsKey contact.Id store)

    [<Fact>]
    let ``Add contact rejects empty name`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore "" validPhone validEmail with
        | Ok _ -> failwith "Expected error"
        | Error EmptyName -> ()
        | Error e -> failwithf "Unexpected error %A" e

    [<Fact>]
    let ``Add contact rejects invalid phone`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore validName "12" validEmail with
        | Ok _ -> failwith "Expected error"
        | Error InvalidPhone -> ()
        | Error e -> failwithf "Unexpected error %A" e

    [<Fact>]
    let ``Add contact rejects invalid email`` () =
        match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone "not-an-email" with
        | Ok _ -> failwith "Expected error"
        | Error InvalidEmail -> ()
        | Error e -> failwithf "Unexpected error %A" e

    [<Fact>]
    let ``Add contact rejects duplicates (same name and phone)`` () =
        let store1 =
            match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
            | Ok (s, _) -> s
            | Error e -> failwithf "Setup failed: %A" e
        match ContactOperations.tryAddContact store1 "  ALICE SMITH  " "+1-555-123-4567" "other@example.com" with
        | Ok _ -> failwith "Expected duplicate error"
        | Error DuplicateContact -> ()
        | Error e -> failwithf "Unexpected error %A" e

    [<Fact>]
    let ``Same name with different phone is allowed`` () =
        let store1 =
            match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
            | Ok (s, _) -> s
            | Error e -> failwithf "Setup failed: %A" e
        match ContactOperations.tryAddContact store1 validName "+1 (555) 999-0000" "alice2@example.com" with
        | Error e -> failwithf "Expected Ok, got %A" e
        | Ok (store2, _) -> Assert.Equal(2, Map.count store2)

    [<Fact>]
    let ``Search by name is case-insensitive and partial`` () =
        let store =
            ContactOperations.emptyStore
            |> fun s ->
                match ContactOperations.tryAddContact s "Alice Smith" "+1 555 123 4567" "a@x.com" with
                | Ok (s2, _) -> s2
                | Error e -> failwithf "%A" e
            |> fun s ->
                match ContactOperations.tryAddContact s "Bob Jones" "+1 555 999 0000" "b@x.com" with
                | Ok (s2, _) -> s2
                | Error e -> failwithf "%A" e
        let results = ContactOperations.searchByName store "ali"
        Assert.Single(results) |> ignore
        Assert.Equal("Alice Smith", results.Head.Name)
        let results2 = ContactOperations.searchByName store "SMITH"
        Assert.Single(results2)

    [<Fact>]
    let ``Search by name with empty query returns empty`` () =
        let store =
            match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
            | Ok (s, _) -> s
            | Error e -> failwithf "%A" e
        Assert.Empty(ContactOperations.searchByName store "   ")

    [<Fact>]
    let ``Search by phone matches normalized digits exactly`` () =
        let store =
            match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
            | Ok (s, _) -> s
            | Error e -> failwithf "%A" e
        // different formatting, same digits -> match
        let hits = ContactOperations.searchByPhone store "15551234567"
        Assert.Single(hits) |> ignore
        // partial phone does not match
        Assert.Empty(ContactOperations.searchByPhone store "5551234")

    [<Fact>]
    let ``Update contact is immutable`` () =
        let store1 =
            match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
            | Ok (s, c) -> s, c
            | Error e -> failwithf "%A" e
        let store, contact = store1
        match ContactOperations.tryUpdateContact store contact.Id "Alice Cooper" "+1 555 777 8888" "coop@x.com" with
        | Error e -> failwithf "Expected Ok, got %A" e
        | Ok (store2, updated) ->
            Assert.Equal("Alice Cooper", updated.Name)
            // original store unchanged
            let original = ContactOperations.tryFindContact store contact.Id
            Assert.True(original.IsSome)
            Assert.Equal(validName, original.Value.Name)
            Assert.Equal(validPhone, original.Value.Phone)
            Assert.Equal(1, Map.count store)
            Assert.Equal(1, Map.count store2)

    [<Fact>]
    let ``Update unknown contact returns ContactNotFound`` () =
        match ContactOperations.tryUpdateContact ContactOperations.emptyStore (System.Guid.NewGuid()) validName validPhone validEmail with
        | Ok _ -> failwith "Expected error"
        | Error (ContactNotFound _) -> ()
        | Error e -> failwithf "Unexpected error %A" e

    [<Fact>]
    let ``Delete contact removes it and is immutable`` () =
        let store1, contact =
            match ContactOperations.tryAddContact ContactOperations.emptyStore validName validPhone validEmail with
            | Ok (s, c) -> s, c
            | Error e -> failwithf "%A" e
        match ContactOperations.tryDeleteContact store1 contact.Id with
        | Error e -> failwithf "Expected Ok, got %A" e
        | Ok store2 ->
            Assert.Equal(0, Map.count store2)
            Assert.True(Map.containsKey contact.Id store1) // original untouched

    [<Fact>]
    let ``Delete unknown contact returns ContactNotFound`` () =
        match ContactOperations.tryDeleteContact ContactOperations.emptyStore (System.Guid.NewGuid()) with
        | Ok _ -> failwith "Expected error"
        | Error (ContactNotFound _) -> ()
        | Error e -> failwithf "Unexpected error %A" e

    [<Fact>]
    let ``Domain validation rules`` () =
        Assert.True(ContactValidation.isValidName "Al")
        Assert.False(ContactValidation.isValidName " A ")
        Assert.True(ContactValidation.isValidPhone "+1 (555) 123-4567")
        Assert.False(ContactValidation.isValidPhone "123")
        Assert.True(ContactValidation.isValidEmail "a.b@example.co.uk")
        Assert.False(ContactValidation.isValidEmail "a@b")
        Assert.False(ContactValidation.isValidEmail "@example.com")
