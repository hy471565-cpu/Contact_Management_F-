// Contact Manager - F# Interactive launcher.
// Runs the real WinForms app without producing unsigned on-disk binaries,
// so Smart App Control / WDAC cannot block it (script code is in-memory,
// framework assemblies are Microsoft-signed).
//
// Usage (from anywhere):  dotnet fsi scripts/run-app.fsx

#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\System.Windows.Forms.dll"
#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\System.Drawing.dll"
#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\System.Drawing.Common.dll"
#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\System.Private.Windows.Core.dll"
#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\System.Private.Windows.GdiPlus.dll"
#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\WindowsBase.dll"
#r @"C:\Program Files\dotnet\shared\Microsoft.WindowsDesktop.App\10.0.9\System.Windows.Forms.Primitives.dll"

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
#load "../src/UI/MainForm.fs"

open System
open System.Threading
open System.Windows.Forms
open ContactManager.UI

// WinForms requires an STA thread; create and run the form entirely on it.
let uiThread =
    Thread(ThreadStart(fun () ->
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)
        let form = MainForm()
        form.Initialize()
        Application.Run(form)))
uiThread.SetApartmentState(ApartmentState.STA)
uiThread.IsBackground <- false
uiThread.Start() |> ignore
uiThread.Join()
