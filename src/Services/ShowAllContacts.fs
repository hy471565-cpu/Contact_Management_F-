namespace ContactManager.Services

open ContactManager.Models

/// FEATURE: Show all contacts (no filter).
/// Thin named entry point over the shared allContacts query so the UI and
/// team members have a stable public interface for this feature.
module ShowAllContacts =

    /// Every contact in the store, ordered by name.
    let showAllContacts (store: ContactStore) : Contact list =
        ContactOperations.allContacts store
