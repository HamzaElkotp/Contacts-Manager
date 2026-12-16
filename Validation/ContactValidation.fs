
module ContactValidation

open System.Text.RegularExpressions



let phoneExists (phone: string) (existingPhones: string list) : bool =

    existingPhones
    |> List.exists (fun existing ->
        not (isNull existing) && existing.Trim() = phone)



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

    | p when phoneExists p existingPhones ->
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



// 1. Name is required.
// 2. Surrounding whitespace is trimmed.
// 3. Minimum 2 characters.
// 4. Maximum 20 characters.
// 5. All characters are allowed.
// 6. Cannot contain only whitespace.

let validateName (name: string) : Result<string, string> =

    let trimmedName =
        if isNull name then "" else name.Trim()

    match trimmedName with

    | "" ->
        Error "Name cannot be empty."

    | n when n.Length < 2 ->
        Error "Name must contain at least 2 characters."

    | n when n.Length > 20 ->
        Error "Name cannot exceed 20 characters."

    | n ->
        Ok n

