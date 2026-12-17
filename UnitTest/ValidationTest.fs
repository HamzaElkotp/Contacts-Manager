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
      PhysicalAddress = None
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

   printfn "\n=== 2. Phone Validation Tests ==="
   check "Valid phone (11 digits)" (validatePhone "01099998888" phoneSource = Ok "01099998888")
   check "Valid phone (7 digits min)" (validatePhone "0101234" emptySource = Ok "0101234")
   check "Valid phone (15 digits max)" (validatePhone "123456789012345" emptySource = Ok "123456789012345")
   check "Trims surrounding spaces" (validatePhone "  01099998888  " emptySource = Ok "01099998888")
   check "Empty phone fails" (Result.isError (validatePhone "" emptySource))
   check "Too short (<7 digits) fails" (Result.isError (validatePhone "123456" emptySource))
   check "Too long (>15 digits) fails" (Result.isError (validatePhone "1234567890123456" emptySource))
   check "Contains letters fails" (Result.isError (validatePhone "01012ABC678" emptySource))
   check "Duplicate phone fails" (Result.isError (validatePhone "01012345678" phoneSource))

   printfn "\n=== 3. Email Validation Tests ==="
   check "Valid Gmail" (validateEmail "ahmed@gmail.com" = Ok (Some "ahmed@gmail.com"))
   check "Valid Outlook (case-insensitive)" (validateEmail "Ahmed@OUTLOOK.COM" = Ok (Some "Ahmed@OUTLOOK.COM"))
   check "Trims surrounding spaces" (validateEmail "  ahmed@gmail.com  " = Ok (Some "ahmed@gmail.com"))
   check "Empty email returns Ok None" (validateEmail "" = Ok None)
   check "Whitespace email returns Ok None" (validateEmail "   " = Ok None)
   check "Null email returns Ok None" (validateEmail null = Ok None)
   check "Missing TLD fails" (Result.isError (validateEmail "ahmed@gmail"))
   check "Missing username fails" (Result.isError (validateEmail "@gmail.com"))
   check "Missing @ fails" (Result.isError (validateEmail "ahmed.com"))
   check "Unsupported domain fails" (Result.isError (validateEmail "john@yahoo.com"))

   printfn "\n=== 3b. Physical Address Validation Tests ==="
   check "Valid address" (validateAddress (Some "Maadi, Cairo") = Ok (Some "Maadi, Cairo"))
   check "Trims surrounding spaces" (validateAddress (Some "  Maadi, Cairo  ") = Ok (Some "Maadi, Cairo"))
   check "None address returns Ok None" (validateAddress None = Ok None)
   check "Empty address returns Ok None" (validateAddress (Some "") = Ok None)
   check "Whitespace address returns Ok None" (validateAddress (Some "   ") = Ok None)
   check "Null address returns Ok None" (validateAddress (Some null) = Ok None)
   check "100 chars is allowed" (Result.isOk (validateAddress (Some (String.replicate 100 "a"))))
   check "Too long (>100 chars) fails" (Result.isError (validateAddress (Some (String.replicate 101 "a"))))
   
   printfn "\n=== 4. Full Contact Validation Tests ==="
   let validData : ContactData = {
      Name = "  Sara  "
      PhoneNumber = " 01122334455 "
      Email = Some " sara@gmail.com "
      PhysicalAddress = Some "  Zamalek, Cairo "
   }
   let expectedValid : ContactData = {
      Name = "Sara"
      PhoneNumber = "01122334455"
      Email = Some "sara@gmail.com"
      PhysicalAddress = Some "Zamalek, Cairo"
   }
   check "Valid full contact (trimmed)" (validateContact validData phoneSource = Ok expectedValid)

   let validNoEmail : ContactData = {
      Name = "Omar"
      PhoneNumber = "01234567890"
      Email = None
      PhysicalAddress = None
   }
   check "Valid contact without email" (validateContact validNoEmail phoneSource = Ok validNoEmail)

   let allInvalid : ContactData = {
      Name = "A"
      PhoneNumber = "01012345678" // duplicate
      Email = Some "bad-email"
      PhysicalAddress = Some (String.replicate 101 "a")
   }
   match validateContact allInvalid phoneSource with
   | Error errs -> check "Collects all 4 errors at once" (errs.Length = 4)
   | Ok _ -> check "Collects all 4 errors at once" false

   printfn "\n=== Summary: %d Passed, %d Failed ===" passed failed