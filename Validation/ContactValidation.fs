
module ContactValidation

open System.Text.RegularExpressions
open Domain


let phoneExists (phone: string) (source: JsonSource) : bool =
    match source with
    | FromPhoneMap phoneMap -> Map.containsKey phone phoneMap
    | _ -> false



// 1. Cannot be empty.
// 2. Must contain between 7 and 15 digits.
// 3. Must contain digits only.
// 4. Surrounding whitespace is trimmed.
// 5. Must be unique.

let validatePhone (phone: string) (source: JsonSource) : Result<string, string> =
    let trimmedPhone =
        if isNull phone then "" else phone.Trim()

    match trimmedPhone with
    | "" -> Error "Phone number cannot be empty."
    | (p: string) when p.Length < 7 || p.Length > 15 ->
        Error "Phone number must contain between 7 and 15 digits."
    | (p: string) when not (p |> Seq.forall (fun c -> c >= '0' && c <= '9')) ->
        Error "Phone number must contain digits only."
    | (p: string) when phoneExists p source ->
        Error "This phone number already exists."
    | (p: string) ->
        Ok p



// 1. Email is optional.
// 2. If entered, it must have a valid format.
// 3. Must end with @gmail.com or @outlook.com.
// 4. Surrounding whitespace is trimmed.
// 5. Email uniqueness is NOT required.

let validateEmail (email: string) : Result<string option, string> =
    let trimmedEmail: string = if isNull email then "" else email.Trim()

    let emailPattern: string =
        @"^[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+(\.[A-Za-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(gmail\.com|outlook\.com)$"

    match trimmedEmail with
    | "" -> Ok None
    | (e: string) when Regex.IsMatch(e, emailPattern, RegexOptions.IgnoreCase) -> Ok (Some e)
    | _ -> Error "Please enter a valid Gmail or Outlook email address."



// 1. Name is required.
// 2. Surrounding whitespace is trimmed.
// 3. Minimum 2 characters.
// 4. Maximum 20 characters.
// 5. All characters are allowed.
// 6. Cannot contain only whitespace.

let validateName (name: string) : Result<string, string> =
    let trimmedName: string = if isNull name then "" else name.Trim()

    match trimmedName with
    | "" -> Error "Name cannot be empty."
    | (n: string) when n.Length < 2 -> Error "Name must contain at least 2 characters."
    | (n: string) when n.Length > 20 -> Error "Name cannot exceed 20 characters."
    | (n: string) -> Ok n


// 1. Physical address is optional.
// 2. Surrounding whitespace is trimmed.
// 3. Empty or whitespace-only input means no address (None).
// 4. Maximum 100 characters.

let validateAddress (address: string option) : Result<string option, string> =
    let trimmedAddress: string =
        match address with
        | Some a when not (isNull a) -> a.Trim()
        | _ -> ""

    match trimmedAddress with
    | "" -> Ok None
    | (a: string) when a.Length > 100 -> Error "Physical address cannot exceed 100 characters."
    | (a: string) -> Ok (Some a)


let validateContact
    (data: ContactData)
    (source: JsonSource)
    : Result<ContactData, string list> =

    let emailInput = data.Email |> Option.defaultValue ""

    match validateName data.Name, validatePhone data.PhoneNumber source, validateEmail emailInput, validateAddress data.PhysicalAddress with
    | Ok validName, Ok validPhone, Ok validEmail, Ok validAddress ->
        Ok {
            Name = validName
            PhoneNumber = validPhone
            Email = validEmail
            PhysicalAddress = validAddress
        }
    | nameRes, phoneRes, emailRes, addressRes ->
        [ nameRes |> Result.map ignore
          phoneRes |> Result.map ignore
          emailRes |> Result.map ignore
          addressRes |> Result.map ignore ]
        |> List.choose (function Error msg -> Some msg | Ok _ -> None)
        |> Error

