module UnitTest.StoreTest

open Domain
open StoreContoller.Store
open StoreContoller.Persistence


let runStoreTest () = 
    let filePath: string = "contacts.json"

    let mutable store: ContactStore = readFromFile filePath


    let mutable  updatedStore: ContactStore = 
        store
        |> addContact { Id = "1"; Name = "Alice"; PhoneNumber = "01011112222"; Email = Some "alice@example.com" }

    printfn "New Contact was Added:\n%s" (FromArray updatedStore.Items |> string)


    updatedStore <-
        updatedStore
        |> addContact { Id = "2"; Name = "Bob"; PhoneNumber = "01033334444"; Email = Some "bob@example.com" }

    printfn "New Contact was Added:\n%s" (FromArray updatedStore.Items |> string)
    
    updatedStore <- 
        updatedStore
        |> replaceContact (Phone "01033334444") { Id = "2"; Name = "Robert"; PhoneNumber = "01099998888"; Email = Some "robert@example.com" }
    
    printfn "Contact was Updated:\n%s" (FromArray updatedStore.Items |> string)

    updatedStore <-
        updatedStore
        |> deleteContact (Id "1")

    printfn "Contact was Deleted:\n%s" (FromArray updatedStore.Items |> string)


    let jsonFromArray: string = toJson (FromArray updatedStore.Items)
    let jsonFromIdMap: string = toJson (FromIdMap updatedStore.ById)
    let jsonFromPhoneMap: string = toJson (FromPhoneMap updatedStore.ByPhone)

    writeToFile filePath (FromIdMap updatedStore.ById)
    printfn "Test completed. JSON written:\n%s" jsonFromIdMap