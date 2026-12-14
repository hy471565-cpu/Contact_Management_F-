namespace ContactManager.Application

open ContactManager.Domain

/// The contact collection is an immutable F# Map keyed by ContactId.
/// Every operation returns a NEW map (or an error); nothing is mutated in place.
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
    let private validateFields (name: string) (phone: string) (email: string) : OperationResult<unit> =
        if ContactValidation.isBlank name then Error EmptyName
        elif name.Trim().Length > 100 then Error NameTooLong
        elif not (ContactValidation.isValidName name) then Error InvalidName
        elif not (ContactValidation.isValidPhone phone) then Error InvalidPhone
        elif not (ContactValidation.isValidEmail email) then Error InvalidEmail
        else Ok ()

    /// Two contacts are duplicates when they share the same normalized name
    /// AND the same normalized phone number. Public so callers (UI, tests,
    /// future features) can reuse the exact same rule.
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

    /// FEATURE A: Add a contact.
    /// Returns the new immutable store on success.
    let tryAddContact (store: ContactStore) (name: string) (phone: string) (email: string)
        : OperationResult<ContactStore * Contact> =
        match validateFields name phone email with
        | Error e -> Error e
        | Ok () ->
            if isDuplicateContact store name phone None then
                Error DuplicateContact
            else
                let contact = {
                    Id = System.Guid.NewGuid()
                    Name = name.Trim()
                    Phone = phone.Trim()
                    Email = ContactValidation.normalizeEmail email
                }
                Ok (Map.add contact.Id contact store, contact)

    /// FEATURE B (name): partial, case-insensitive name search.
    let searchByName (store: ContactStore) (query: string) : Contact list =
        let q = ContactValidation.normalizeName query
        if System.String.IsNullOrWhiteSpace q then []
        else
            store.Values
            |> Seq.filter (fun c ->
                ContactValidation.normalizeName c.Name
                |> fun n -> n.Contains q)
            |> Seq.sortBy (fun c -> c.Name.ToLowerInvariant())
            |> Seq.toList

    /// FEATURE B (phone): exact phone-number search on normalized digits.
    let searchByPhone (store: ContactStore) (query: string) : Contact list =
        let q = ContactValidation.normalizePhone query
        if System.String.IsNullOrWhiteSpace query || q.Length = 0 then []
        else
            store.Values
            |> Seq.filter (fun c -> ContactValidation.normalizePhone c.Phone = q)
            |> Seq.sortBy (fun c -> c.Name.ToLowerInvariant())
            |> Seq.toList

    /// Partial phone search: substring match on normalized digits.
    /// Requires at least 3 digits in the query to avoid overly broad matches.
    let searchByPhonePartial (store: ContactStore) (query: string) : Contact list =
        let q = PhoneNumber.normalize query
        if q.Length < 3 then []
        else
            store.Values
            |> Seq.filter (fun c -> (PhoneNumber.normalize c.Phone).Contains q)
            |> Seq.sortBy (fun c -> c.Name.ToLowerInvariant())
            |> Seq.toList

    /// Ranked name search. Score: exact normalized match = 3,
    /// starts-with = 2, substring = 1. Sorted by score desc, then name asc.
    let searchByNameRanked (store: ContactStore) (query: string) : (Contact * int) list =
        let q = ContactValidation.normalizeName query
        if System.String.IsNullOrWhiteSpace q then []
        else
            store.Values
            |> Seq.choose (fun c ->
                let n = ContactValidation.normalizeName c.Name
                let score =
                    if n = q then 3
                    elif n.StartsWith q then 2
                    elif n.Contains q then 1
                    else 0
                if score > 0 then Some(c, score) else None)
            |> Seq.sortBy (fun (c, score) -> (-score, c.Name.ToLowerInvariant()))
            |> Seq.toList

    /// Combined search across name, phone digits and email.
    /// Returns deduplicated contacts sorted by name.
    let searchAll (store: ContactStore) (query: string) : Contact list =
        let qName = ContactValidation.normalizeName query
        let qDigits = PhoneNumber.normalize query
        let qEmail = ContactValidation.normalizeEmail query
        if System.String.IsNullOrWhiteSpace query then []
        else
            store.Values
            |> Seq.filter (fun c ->
                let n = ContactValidation.normalizeName c.Name
                let nameHit =
                    qName.Length > 0 && (n = qName || n.StartsWith qName || n.Contains qName)
                let phoneHit = qDigits.Length >= 3 && (PhoneNumber.normalize c.Phone).Contains qDigits
                let emailHit = qEmail.Length > 0 && c.Email.ToLowerInvariant().Contains qEmail
                nameHit || phoneHit || emailHit)
            |> Seq.sortBy (fun c -> c.Name.ToLowerInvariant())
            |> Seq.toList

    /// FEATURE C: Edit a contact immutably.
    /// Returns the new store; the original store is unchanged.
    let tryUpdateContact (store: ContactStore) (id: ContactId) (name: string) (phone: string) (email: string)
        : OperationResult<ContactStore * Contact> =
        match validateFields name phone email with
        | Error e -> Error e
        | Ok () ->
            match Map.tryFind id store with
            | None -> Error (ContactNotFound id)
            | Some _ ->
                if isDuplicateContact store name phone (Some id) then
                    Error DuplicateContact
                else
                    let updated = {
                        Id = id
                        Name = name.Trim()
                        Phone = phone.Trim()
                        Email = ContactValidation.normalizeEmail email
                    }
                    Ok (Map.add id updated store, updated)

    /// FEATURE D: Delete a contact immutably.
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

    /// Lookup a single contact by id.
    let tryFindContact (store: ContactStore) (id: ContactId) : Contact option =
        Map.tryFind id store
