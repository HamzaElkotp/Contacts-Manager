// For more information see https://aka.ms/fsharp-console-apps
open UnitTest.StoreTest
open UnitTest.ValidationTest

[<EntryPoint>]
let main _ =
   printfn "Hello from F#"
   runValidationTest ()
   // runStoreTest () |> ignore
   0