namespace ContactManager.UI

open System
open System.Windows.Forms

module Program =
    [<EntryPoint>]
    [<STAThread>]
    let main _ =
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(false)
        let form = MainForm()
        form.Initialize()
        Application.Run(form) |> ignore
        0
