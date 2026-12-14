namespace ContactManager.Domain

/// Unique identifier for a contact.
type ContactId = System.Guid

/// Immutable contact record. Contact information is stored using an F# record
/// as required by the official assignment ("Use Map or Record").
type Contact = {
    Id: ContactId
    Name: string
    Phone: string
    Email: string
}

/// Domain-level validation helpers. All functions are pure.
module ContactValidation =

    let isBlank (value: string) = System.String.IsNullOrWhiteSpace value

    /// Name must be non-empty and trimmed.
    let isValidName (name: string) =
        not (isBlank name) && name.Trim().Length >= 2

    /// Phone must contain 7-15 digits (E.164 style length check).
    let isValidPhone (phone: string) =
        if isBlank phone then false
        else
            let digitCount =
                phone
                |> Seq.filter (fun c -> System.Char.IsDigit c)
                |> Seq.length
            digitCount >= 7 && digitCount <= 15

    /// Email must contain a non-empty local part, '@', a domain with a dot,
    /// and a non-empty top-level domain.
    let isValidEmail (email: string) =
        if isBlank email then false
        else
            let e = email.Trim()
            let atIndex = e.IndexOf('@')
            let hasLocal = atIndex > 0
            let hasDomain =
                atIndex >= 0 &&
                let rest = e.Substring(atIndex + 1)
                let dotIndex = rest.LastIndexOf('.')
                dotIndex > 0 && dotIndex < rest.Length - 1
            hasLocal && hasDomain

    /// Normalized phone key: digits only, used for exact phone comparisons.
    let normalizePhone (phone: string) =
        phone
        |> Seq.filter (fun c -> System.Char.IsDigit c)
        |> Seq.toArray
        |> System.String

    /// Normalized name key: trimmed, lower-cased, used for case-insensitive
    /// search and duplicate detection.
    let normalizeName (name: string) = name.Trim().ToLowerInvariant()
