namespace ContactManager.Application

open ContactManager.Domain

/// FEATURE: combined search across name, phone digits and email.
/// Returns deduplicated contacts sorted by name.
module SearchAll =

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
