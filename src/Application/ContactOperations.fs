namespace ContactManager.Application

open ContactManager.Domain

/// The contact collection is an immutable F# Map keyed by ContactId.
/// Every feature operation returns a NEW map (or an error); nothing is
/// mutated in place. This file is the shared kernel: types and helpers
/// used by every feature module. Feature implementations live in their
/// own files (AddContact.fs, SearchByName.fs, ...).
type ContactStore = Map<ContactId, Contact>

/// Domain errors returned through Result instead of exceptions.
type ContactError =
    | EmptyName
    | NameTooLong
    | InvalidName
    | InvalidPhone
    | InvalidEmail
    | DuplicateContact
    | ContactNotFound of ContactId
    | NoContactSelected

type OperationResult<'T> = Result<'T, ContactError>

module ContactOperations =

    /// Empty store.
    let emptyStore : ContactStore = Map.empty

    /// All contacts in the store, ordered by name.
    let allContacts (store: ContactStore) : Contact list =
        store.Values |> Seq.sortBy (fun c -> c.Name.ToLowerInvariant()) |> Seq.toList

    /// Validate raw input fields into a contact draft.
    /// Shared by AddContact and EditContact so both enforce identical rules.
    let validateFields (name: string) (phone: string) (email: string) : OperationResult<unit> =
        if ContactValidation.isBlank name then Error EmptyName
        elif name.Trim().Length > 100 then Error NameTooLong
        elif not (ContactValidation.isValidName name) then Error InvalidName
        elif not (ContactValidation.isValidPhone phone) then Error InvalidPhone
        elif not (ContactValidation.isValidEmail email) then Error InvalidEmail
        else Ok ()

    /// Two contacts are duplicates when they share the same normalized name
    /// AND the same normalized phone number. Public so callers (UI, tests,
    /// feature modules) can reuse the exact same rule.
    let isDuplicateContact (store: ContactStore) (name: string) (phone: string) (excludeId: ContactId option) : bool =
        let targetName = ContactValidation.normalizeName name
        let targetPhone = ContactValidation.normalizePhone phone
        store.Values
        |> Seq.exists (fun c ->
            match excludeId with
            | Some id when id = c.Id -> false
            | _ ->
                ContactValidation.normalizeName c.Name = targetName
                && ContactValidation.normalizePhone c.Phone = targetPhone)

    /// Lookup a single contact by id.
    let tryFindContact (store: ContactStore) (id: ContactId) : Contact option =
        Map.tryFind id store
