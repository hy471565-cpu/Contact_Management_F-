namespace ContactManager.Application

open ContactManager.Domain

/// FEATURE D: Delete contacts immutably.
module DeleteContact =

    /// Delete a single contact. Returns the new store.
    let tryDeleteContact (store: ContactStore) (id: ContactId) : OperationResult<ContactStore> =
        if Map.containsKey id store then
            Ok (Map.remove id store)
        else
            Error (ContactNotFound id)

    /// Batch delete: removes all ids that exist, reports which were missing.
    /// Pure and immutable; returns (newStore, deletedIds, missingIds).
    let tryDeleteContacts (store: ContactStore) (ids: ContactId list)
        : ContactStore * ContactId list * ContactId list =
        let existing, missing = ids |> List.partition (fun id -> Map.containsKey id store)
        let newStore = List.fold (fun s id -> Map.remove id s) store existing
        (newStore, existing, missing)
