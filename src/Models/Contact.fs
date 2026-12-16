namespace ContactManager.Models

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
