module UnitTest.ValidationTest

open Domain
open ContactValidation

let runValidationTest () =
   let mutable passed = 0
   let mutable failed = 0

   let check (testName: string) (condition: bool) =
      if condition then
         passed <- passed + 1
         printfn "[PASS] %s" testName
      else
         failed <- failed + 1
         printfn "[FAIL] %s" testName

   // Seed a phone map with one existing contact for uniqueness checks
   let existingContact : Contact = {
      Id = "1"
      Name = "Existing User"
      PhoneNumber = "01012345678"
      Email = Some "existing@gmail.com"
      
   }
   let phoneSource = FromPhoneMap (Map.ofList [ (existingContact.PhoneNumber, existingContact) ])
   let emptySource = FromPhoneMap Map.empty
   printfn "=== 1. Name Validation Tests ==="
   check "Valid name" (validateName "Ahmed Ali" = Ok "Ahmed Ali")
   check "Trims surrounding spaces" (validateName "  Ahmed  " = Ok "Ahmed")
   check "Empty name fails" (Result.isError (validateName ""))
   check "Whitespace-only name fails" (Result.isError (validateName "    "))
   check "Null name fails" (Result.isError (validateName null))
   check "Too short (1 char) fails" (Result.isError (validateName "A"))
   check "Too long (>20 chars) fails" (Result.isError (validateName (String.replicate 21 "a")))