namespace ContactManager.Application

open ContactManager.Domain

/// FEATURE A: Add a contact.
/// Returns the new immutable store on success; the input store is unchanged.
module AddContact =

    let tryAddContact (store: ContactStore) (name: string) (phone: string) (email: string)
        : OperationResult<ContactStore * Contact> =
        match ContactOperations.validateFields name phone email with
        | Error e -> Error e
        | Ok () ->
            if ContactOperations.isDuplicateContact store name phone None then
                Error DuplicateContact
            else
                let contact = {
                    Id = System.Guid.NewGuid()
                    Name = name.Trim()
                    Phone = phone.Trim()
                    Email = ContactValidation.normalizeEmail email
                }
                Ok (Map.add contact.Id contact store, contact)
