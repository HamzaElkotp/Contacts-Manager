module Utils.PrintError

open Domain

let printError (err: StoreError) =
   match err with
   | NotFound key ->
      printfn "[ERROR] Contact not found: %A" key
   | ValidationErrors errs ->
      printfn "[ERROR] Validation failed:\n  - %s" (String.concat "\n  - " errs)
   | PersistenceError message ->
      printfn "[ERROR] Storage failed: %s" message

      