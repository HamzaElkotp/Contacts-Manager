// For more information see https://aka.ms/fsharp-console-apps
open UnitTest.StoreTest

[<EntryPoint>]
let main _ =
   printfn "Hello from F#"
   runStoreTest () |> ignore
   0