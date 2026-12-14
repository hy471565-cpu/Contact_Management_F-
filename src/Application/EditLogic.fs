namespace ContactManager.Application

open ContactManager.Domain

/// Small pure state machine for the WinForms edit mode.
/// The UI holds an EditMode value; transitions are pure functions.
type EditMode =
    | Browsing
    | Editing of ContactId

module EditMode =

    /// Enter edit mode for a contact.
    let beginEdit (id: ContactId) : EditMode = Editing id

    /// Leave edit mode (cancel or after save).
    let endEdit () : EditMode = Browsing

    /// True while a contact is loaded for editing.
    let isEditing (mode: EditMode) : bool =
        match mode with
        | Browsing -> false
        | Editing _ -> true

    /// The contact being edited, if any.
    let targetId (mode: EditMode) : ContactId option =
        match mode with
        | Browsing -> None
        | Editing id -> Some id

    /// The Add button should act as Save only while editing a known contact.
    let shouldUpdate (mode: EditMode) : bool = isEditing mode
