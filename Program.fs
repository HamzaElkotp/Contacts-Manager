open System
open System.Windows.Forms
open App.ContactService
open Gui

let private loadInitialState () : AppState option =
    match loadState defaultFilePath with
    | Ok state -> Some state
    | Error err ->
        let prompt =
            sprintf
                "%s%s%sFile: %s%s%sOpen anyway with an empty list?"
                (formatError err)
                Environment.NewLine
                Environment.NewLine
                defaultFilePath
                Environment.NewLine
                Environment.NewLine

        let choice =
            MessageBox.Show(
                prompt,
                "Contact Load Error",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Error)

        if choice = DialogResult.Yes then Some (emptyState defaultFilePath)
        else None

[<STAThread; EntryPoint>]
let main _ =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault(false)
    Theme.loadSavedMode ()

    try
        match loadInitialState () with
        | None -> 1
        | Some initialState ->
            use mainForm = MainWindow.create initialState
            Application.Run(mainForm)
            0
    finally
        Theme.Fonts.disposeAll ()
