namespace ContactManager.Tests

open Xunit
open ContactManager.Domain
open ContactManager.Application

module Member5Tests =

    let private add name phone email store =
        match ContactOperations.tryAddContact store name phone email with
        | Ok (s, _) -> s
        | Error e -> failwithf "%A" e

    [<Fact>]
    let ``EditMode transitions are pure`` () =
        let id = System.Guid.NewGuid()
        let editing = EditMode.beginEdit id
        Assert.True(EditMode.isEditing editing)
        Assert.Equal(Some id, EditMode.targetId editing)
        Assert.True(EditMode.shouldUpdate editing)
        let back = EditMode.endEdit ()
        Assert.False(EditMode.isEditing back)
        Assert.Equal(None, EditMode.targetId back)
        Assert.False(EditMode.shouldUpdate back)

    [<Fact>]
    let ``Browsing mode does not update`` () =
        Assert.False(EditMode.isEditing EditMode.Browsing)
        Assert.Equal(None, EditMode.targetId EditMode.Browsing)

    [<Fact>]
    let ``Save path in edit mode updates instead of adding`` () =
        // Simulates what MainForm.SaveContact does in edit mode:
        // tryUpdateContact on the stored id, store count stays the same.
        let store =
            ContactOperations.emptyStore
            |> add "Alice" "+1 555 123 4567" "a@x.com"
        let id = (ContactOperations.allContacts store).Head.Id
        match ContactOperations.tryUpdateContact store id "Alice Cooper" "+1 555 777 8888" "c@x.com" with
        | Error e -> failwithf "%A" e
        | Ok (store2, updated) ->
            Assert.Equal(1, Map.count store2) // updated, not duplicated
            Assert.Equal("Alice Cooper", updated.Name)
            Assert.Equal("Alice", (ContactOperations.tryFindContact store id).Value.Name) // original immutable
