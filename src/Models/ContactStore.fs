namespace ContactManager.Models

/// The contact collection is an immutable F# Map keyed by ContactId.
/// Every service operation returns a NEW map (or an error); nothing is
/// mutated in place.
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
