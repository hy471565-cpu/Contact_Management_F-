// Contact Management System - F# Interactive verification script.
// Run from the repository root:  dotnet fsi scripts/verify.fsx
// Exercises all official operations plus member-task extensions.
// Exits non-zero if any check fails. Does NOT require building the solution.

#load "../src/Models/Contact.fs"
#load "../src/Models/PhoneNumber.fs"
#load "../src/Models/ContactStore.fs"
#load "../src/Models/EditLogic.fs"
#load "../src/Services/ContactValidation.fs"
#load "../src/Services/ContactOperations.fs"
#load "../src/Services/AddContact.fs"
#load "../src/Services/ShowAllContacts.fs"
#load "../src/Services/SearchByName.fs"
#load "../src/Services/SearchByPhone.fs"
#load "../src/Services/SearchAll.fs"
#load "../src/Services/EditContact.fs"
#load "../src/Services/DeleteContact.fs"
#load "../src/Services/ExportContacts.fs"
#load "../src/Services/ImportContacts.fs"
#load "../src/Infrastructure/ContactRepository.fs"
#load "../src/Infrastructure/AuditLog.fs"

open System
open System.IO
open ContactManager.Models
open ContactManager.Services
open ContactManager.Infrastructure

let mutable failures = 0
let check name cond =
    if cond then printfn "PASS %s" name
    else (failures <- failures + 1; printfn "FAIL %s" name)

let private add name phone email (store: ContactStore) =
    match AddContact.tryAddContact store name phone email with
    | Ok (s, _) -> s
    | Error e -> failwithf "%A" e

// ---------- Core: Add ----------
let r1 = AddContact.tryAddContact ContactOperations.emptyStore "Alice Smith" "+1 (555) 123-4567" "  Alice@Example.COM "
let s1, c1 =
    match r1 with
    | Error e -> check "add valid" false; printfn "%A" e; ContactOperations.emptyStore, Unchecked.defaultof<Contact>
    | Ok (s, c) ->
        check "add valid" (Map.count s = 1)
        check "email normalized" (c.Email = "alice@example.com")
        s, c

check "empty name" (match AddContact.tryAddContact ContactOperations.emptyStore "" "1234567" "a@b.co" with Error EmptyName -> true | _ -> false)
check "name too long" (match AddContact.tryAddContact ContactOperations.emptyStore (String.replicate 101 "a") "1234567" "a@b.co" with Error NameTooLong -> true | _ -> false)
check "bad phone" (match AddContact.tryAddContact ContactOperations.emptyStore "Al" "12" "a@b.co" with Error InvalidPhone -> true | _ -> false)
check "phone letters" (match AddContact.tryAddContact ContactOperations.emptyStore "Al" "call-me" "a@b.co" with Error InvalidPhone -> true | _ -> false)
check "bad email" (match AddContact.tryAddContact ContactOperations.emptyStore "Al" "1234567" "nope" with Error InvalidEmail -> true | _ -> false)
check "email double @" (match AddContact.tryAddContact ContactOperations.emptyStore "Al" "1234567" "a@b@c.com" with Error InvalidEmail -> true | _ -> false)
check "dup" (match AddContact.tryAddContact s1 "alice smith" "15551234567" "z@z.com" with Error DuplicateContact -> true | _ -> false)
check "isDuplicateContact" (ContactOperations.isDuplicateContact s1 "ALICE SMITH" "1-555-123-4567" None)

// ---------- Core: Search ----------
let s3 =
    s1
    |> add "Bob Alice" "+1 555 999 0000" "b@x.com"
    |> add "Carol" "+1 555 666 7777" "carol@x.com"
check "search name partial ci" (SearchByName.searchByName s3 "ALI" |> List.length = 2)
check "search name empty" (SearchByName.searchByName s3 "  " |> List.isEmpty)
check "search phone exact" (SearchByPhone.searchByPhone s3 "15559990000" |> List.length = 1)
check "search phone partial no" (SearchByPhone.searchByPhone s3 "555999" |> List.isEmpty)
check "search phone partial yes" (SearchByPhone.searchByPhonePartial s3 "555999" |> List.length = 1)
check "search all email" (SearchAll.searchAll s3 "carol@x" |> List.length = 1)
let ranked = SearchByName.searchByNameRanked s3 "alice"
check "ranked non-empty" (not ranked.IsEmpty)
check "ranked sorted" (ranked |> List.map snd |> List.pairwise |> List.forall (fun (a,b) -> a >= b))

// ---------- Core: Update ----------
let cid = c1.Id
let s4 =
    match EditContact.tryUpdateContact s3 cid "Alice Cooper" "+1 555 777 8888" "COOP@X.COM" with
    | Error e -> check "update" false; printfn "%A" e; s3
    | Ok (ns, u) ->
        check "update" (u.Name = "Alice Cooper" && u.Email = "coop@x.com")
        check "update immutable" ((ContactOperations.tryFindContact s3 cid).Value.Name = "Alice Smith")
        ns

// ---------- EditMode (Member 5) ----------
let em = EditMode.beginEdit cid
check "editmode begin" (EditMode.isEditing em && EditMode.targetId em = Some cid)
check "editmode end" (not (EditMode.isEditing (EditMode.endEdit ())))

// ---------- Core: Delete + batch (Member 6) ----------
let s5 =
    match DeleteContact.tryDeleteContact s4 cid with
    | Error _ -> check "delete" false; s4
    | Ok ns ->
        check "delete" (Map.count ns = 2)
        check "delete immutable" (Map.count s4 = 3)
        ns
let ids = ContactOperations.allContacts s5 |> List.map (fun c -> c.Id)
let ns, del, miss = DeleteContact.tryDeleteContacts s5 (ids @ [Guid.NewGuid()])
check "batch delete" (Map.count ns = 0 && del.Length = 2 && miss.Length = 1)

// ---------- PhoneNumber (Member 4) ----------
check "phone tryCreate" (PhoneNumber.tryCreate "+1 (555) 123-4567" |> Result.isOk)
check "phone format" ((match PhoneNumber.tryCreate "5551234567" with Ok p -> PhoneNumber.formatDisplay p | Error _ -> "") = "(555) 123-4567")

// ---------- Persistence + Audit ----------
let tmp = Path.Combine(Path.GetTempPath(), $"cm-verify-{Guid.NewGuid()}.json")
let auditTmp = Path.Combine(Path.GetTempPath(), $"cm-audit-{Guid.NewGuid()}.log")
try
    ContactRepository.save s5 (Some tmp)
    let loaded = ContactRepository.load (Some tmp)
    check "persist" (Map.count loaded = 2)
    AuditLog.logDeletes (ContactOperations.allContacts s5) (Some auditTmp)
    check "audit" ((File.ReadAllLines auditTmp).Length = 2)
finally
    if File.Exists tmp then File.Delete tmp |> ignore
    if File.Exists auditTmp then File.Delete auditTmp |> ignore

// ---------- CSV export/import (bonus) ----------
let csvText = ExportContacts.toCsv (ContactOperations.allContacts s5)
check "csv header" (csvText.StartsWith "Name,Phone,Email")
check "csv rows" ((csvText.Split("\r\n").Length) = 3)
let imp = ImportContacts.importCsv ContactOperations.emptyStore "Name,Phone,Email\nZed,+1 555 000 1111,zed@x.com\nBad,,x\n"
check "import count" (imp.Imported = 1 && imp.Rejected = 1)
check "import store" (ContactOperations.allContacts imp.Store |> List.length = 1)

printfn "---"
if failures = 0 then printfn "ALL CHECKS PASSED" else printfn "%d FAILURES" failures
exit failures
