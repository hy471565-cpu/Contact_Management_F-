namespace ContactManager.Application

open ContactManager.Domain

/// FEATURE B (phone): phone-number search on normalized digits.
module SearchByPhone =

    /// Exact phone-number search on normalized digits.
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
