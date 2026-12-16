// For more information see https://aka.ms/fsharp-console-apps
open UnitTest.StoreTest

printfn "Hello from F#"

[<EntryPoint>]
let main _ =
   runStoreTest () |> ignore
   0