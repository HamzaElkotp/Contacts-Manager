// For more information see https://aka.ms/fsharp-console-apps
open UnitTest.StoreTest
open UnitTest.ValidationTest

[<EntryPoint>]
let main _ =
   let filePath: string = "contacts.json"
   printfn "Hello from F#"
   runValidationTest ()
   // runStoreTest (filePath) |> ignore
   0