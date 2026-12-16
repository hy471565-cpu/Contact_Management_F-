namespace ContactManager.Models

/// Phone number representation: keeps the raw display form and the normalized
/// digit sequence used for comparison and search.
type PhoneNumber = {
    Raw: string
    Digits: string
}

module PhoneNumber =

    /// Digits only (same rule as ContactValidation.normalizePhone in Services).
    let normalize (raw: string) =
        raw
        |> Seq.filter (fun c -> System.Char.IsDigit c)
        |> Seq.toArray
        |> System.String

    /// Valid = no letters, 7-15 digits (consistent with ContactValidation).
    let isValid (raw: string) =
        not (System.String.IsNullOrWhiteSpace raw)
        && not (raw |> Seq.exists (fun c -> System.Char.IsLetter c))
        &&
        let digitCount = raw |> Seq.filter System.Char.IsDigit |> Seq.length
        digitCount >= 7 && digitCount <= 15

    /// Smart constructor. Returns Error with a reason on invalid input.
    let tryCreate (raw: string) : Result<PhoneNumber, string> =
        if isValid raw then
            Ok { Raw = raw.Trim(); Digits = normalize raw }
        else
            Error "Phone must contain 7-15 digits and no letters."

    /// Best-effort human-readable formatting:
    ///   10 digits        -> "(AAA) BBB-CCCC"
    ///   11 digits "1..." -> "+1 (AAA) BBB-CCCC"
    ///   anything else    -> original raw text
    let formatDisplay (p: PhoneNumber) : string =
        let d = p.Digits
        let area (d: string) = d.Substring(0, 3)
        let prefix (d: string) = d.Substring(3, 3)
        let line (d: string) = d.Substring(6)
        if d.Length = 10 then
            sprintf "(%s) %s-%s" (area d) (prefix d) (line d)
        elif d.Length = 11 && d.[0] = '1' then
            sprintf "+1 (%s) %s-%s" (area (d.Substring(1))) (prefix (d.Substring(1))) (line (d.Substring(1)))
        else
            p.Raw
