namespace ContactManager.Application

open ContactManager.Domain

/// FEATURE B (name): name-based search.
/// Partial, case-insensitive matching plus a ranked variant.
module SearchByName =

    /// Partial, case-insensitive name search.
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
