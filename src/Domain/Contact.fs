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

    /// Name must be non-empty, trimmed, 2-100 characters, no control characters.
    let isValidName (name: string) =
        if isBlank name then false
        else
            let t = name.Trim()
            t.Length >= 2 && t.Length <= 100
            && not (t |> Seq.exists (fun c -> System.Char.IsControl c))

    /// Phone must contain 7-15 digits and no letters (E.164 style length check).
    let isValidPhone (phone: string) =
        if isBlank phone then false
        else
            let hasLetter = phone |> Seq.exists (fun c -> System.Char.IsLetter c)
            let digitCount =
                phone
                |> Seq.filter (fun c -> System.Char.IsDigit c)
                |> Seq.length
            not hasLetter && digitCount >= 7 && digitCount <= 15

    /// Email must be <= 254 chars, contain a single '@' with a non-empty local
    /// part, no consecutive dots, and a domain with a dot and non-empty TLD.
    let isValidEmail (email: string) =
        if isBlank email then false
        else
            let e = email.Trim()
            if e.Length > 254 || e.Contains("..") then false
            else
                let atIndex = e.IndexOf('@')
                let hasLocal = atIndex > 0
                let singleAt =
                    atIndex >= 0 && not (e.Substring(atIndex + 1).Contains("@"))
                let hasDomain =
                    atIndex >= 0 &&
                    let rest = e.Substring(atIndex + 1)
                    let dotIndex = rest.LastIndexOf('.')
                    dotIndex > 0 && dotIndex < rest.Length - 1
                hasLocal && singleAt && hasDomain

    /// Normalized phone key: digits only, used for exact phone comparisons.
    let normalizePhone (phone: string) =
        phone
        |> Seq.filter (fun c -> System.Char.IsDigit c)
        |> Seq.toArray
        |> System.String

    /// Normalized name key: trimmed, lower-cased, used for case-insensitive
    /// search and duplicate detection.
    let normalizeName (name: string) = name.Trim().ToLowerInvariant()

    /// Normalized email key: trimmed, lower-cased, used for consistent storage
    /// and comparison.
    let normalizeEmail (email: string) = email.Trim().ToLowerInvariant()
