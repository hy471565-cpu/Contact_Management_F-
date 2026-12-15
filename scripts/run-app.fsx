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

#load "../src/Domain/Contact.fs"
#load "../src/Domain/PhoneNumber.fs"
#load "../src/Application/ContactOperations.fs"
#load "../src/Application/EditLogic.fs"
#load "../src/Application/AddContact.fs"
#load "../src/Application/ShowAllContacts.fs"
#load "../src/Application/SearchByName.fs"
#load "../src/Application/SearchByPhone.fs"
#load "../src/Application/SearchAll.fs"
#load "../src/Application/EditContact.fs"
#load "../src/Application/DeleteContact.fs"
#load "../src/Application/ExportContacts.fs"
#load "../src/Application/ImportContacts.fs"
#load "../src/Infrastructure/ContactRepository.fs"
#load "../src/Infrastructure/AuditLog.fs"
#load "../src/App/MainForm.fs"

open System
open System.Threading
open System.Windows.Forms
open ContactManager.App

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
