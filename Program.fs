open System.Drawing
open System.Windows.Forms

[<EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)

    let form = new Form()
    form.Text <- "Contact Manager"
    form.ClientSize <- Size(800, 500)
    form.StartPosition <- FormStartPosition.CenterScreen

    Application.Run(form)
    0