module UnitTest.StoreTest

open Domain
open StoreContoller.Store
open StoreContoller.Persistence
open Utils.PrintError


let runStoreTest () = 
    let filePath: string = "contacts-store-test.json"
    let mutable store: ContactStore = readFromFile filePath
    let mutable  updatedStore: ContactStore = store

    let apply (label: string) (result: Result<ContactStore, StoreError>) =
        match result with
        | Ok (newStore: ContactStore) ->
            updatedStore <- newStore
            // FIX: use 'toJson' instead of 'string'
            printfn "%s:\n%s\n" label (FromArray updatedStore.Items |> toJson)
        | Error (err: StoreError) ->
            printfn "%s FAILED:" label
            printError err
            printfn ""

    // 1. Add Alice (FIX: @gmail.com instead of @example.com)
    updatedStore
    |> addContact {Name = "Alice"; PhoneNumber = "01011112222"; Email = Some "alice@gmail.com"; PhysicalAddress = Some "Maadi, Cairo" }
    |> apply "New Contact Added (Alice)"

    // 2. Add Bob (FIX: @outlook.com instead of @example.com)
    updatedStore
    |> addContact { Name = "Bob"; PhoneNumber = "01033334444"; Email = Some "bob@outlook.com"; PhysicalAddress = None }
    |> apply "New Contact Added (Bob)"

    // 3. Replace Bob -> Robert (FIX: pass ContactData directly; no findContact or Id needed)
    updatedStore
    |> replaceContact (Phone "01033334444") { Name = "Robert"; PhoneNumber = "01099998888"; Email = Some "robert@gmail.com"; PhysicalAddress = Some "Dokki, Giza" }
    |> apply "Contact Updated (Bob -> Robert)"

    // 4. Delete Alice (FIX: delete by Phone since Id is now a generated GUID)
    updatedStore
    |> deleteContact (Phone "01011112222")
    |> apply "Contact Deleted (Alice)"

    // 5. Serialize and write to disk
    let jsonFromArray: string = toJson (FromArray updatedStore.Items)
    let jsonFromIdMap: string = toJson (FromIdMap updatedStore.ById)
    let jsonFromPhoneMap: string = toJson (FromPhoneMap updatedStore.ByPhone)

    writeToFile filePath (FromIdMap updatedStore.ById)
    printfn "Test completed. JSON written:\n%s" jsonFromIdMap