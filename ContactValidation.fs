
module ContactValidation

open System.Text.RegularExpressions


// 1. Cannot be empty.
// 2. Must contain between 7 and 15 digits.
// 3. Must contain digits only.
// 4. Surrounding whitespace is trimmed.
// 5. Must be unique.

let validatePhone (phone: string) (existingPhones: string list) : Result<string, string> =

    let trimmedPhone =
        if isNull phone then "" else phone.Trim()

    match trimmedPhone with

    | "" ->
        Error "Phone number cannot be empty."

    | p when p.Length < 7 || p.Length > 15 ->
        Error "Phone number must contain between 7 and 15 digits."

    | p when not (p |> Seq.forall (fun c -> c >= '0' && c <= '9')) ->
        Error "Phone number must contain digits only."

    | p when existingPhones |> List.exists (fun existing ->
        not (isNull existing) && existing.Trim() = p) ->
        Error "This phone number already exists."

    | p ->
        Ok p


// 1. Email is optional.
// 2. If entered, it must have a valid format.
// 3. Must end with @gmail.com or @outlook.com.
// 4. Surrounding whitespace is trimmed.
// 5. Email uniqueness is NOT required.

let validateEmail (email: string) : Result<string option, string> =

    let trimmedEmail =
        if isNull email then "" else email.Trim()

    let emailPattern =
        @"^[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(gmail\.com|outlook\.com)$"

    match trimmedEmail with

    | "" ->
        Ok None

    | e when Regex.IsMatch(e, emailPattern, RegexOptions.IgnoreCase) ->
        Ok (Some e)

    | _ ->
        Error "Please enter a valid Gmail or Outlook email address."
