namespace ContactManager.Application

open ContactManager.Domain

/// FEATURE C: Edit a contact immutably.
/// Returns the new store; the original store is unchanged.
module EditContact =

    let tryUpdateContact (store: ContactStore) (id: ContactId) (name: string) (phone: string) (email: string)
        : OperationResult<ContactStore * Contact> =
        match ContactOperations.validateFields name phone email with
        | Error e -> Error e
        | Ok () ->
            match Map.tryFind id store with
            | None -> Error (ContactNotFound id)
            | Some _ ->
                if ContactOperations.isDuplicateContact store name phone (Some id) then
                    Error DuplicateContact
                else
                    let updated = {
                        Id = id
                        Name = name.Trim()
                        Phone = phone.Trim()
                        Email = ContactValidation.normalizeEmail email
                    }
                    Ok (Map.add id updated store, updated)
