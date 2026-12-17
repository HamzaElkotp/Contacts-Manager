module UnitTest.StoreTest

open System
open Domain
open StoreController.Store
open StoreController.Persistence
open Utils.PrintError


let runStoreTest () = 
    let filePath: string = "contacts-store-test.json"
    let mutable store: ContactStore =
        match readFromFile filePath with
        | Ok loaded -> loaded
        | Error err ->
            printError err
            emptyStore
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

    match writeToFile filePath (FromIdMap updatedStore.ById) with
    | Ok () -> printfn "Test completed. JSON written:\n%s" jsonFromIdMap
    | Error err -> printError err

    // 6. Read the file back: contacts (including optional fields) must survive the round-trip
    match readFromFile filePath with
    | Ok reloaded when reloaded.Items = updatedStore.Items -> printfn "[PASS] Round-trip through JSON file"
    | Ok _ -> printfn "[FAIL] Round-trip through JSON file: data changed"
    | Error err -> printfn "[FAIL] Round-trip through JSON file"; printError err

    // 7. Broken files must return an error instead of crashing
    match fromJson "{ not valid json" with
    | Error (PersistenceError _) -> printfn "[PASS] Invalid JSON returns PersistenceError"
    | _ -> printfn "[FAIL] Invalid JSON returns PersistenceError"

    let duplicatePhones =
        """[ { "Id": "1", "Name": "A1", "PhoneNumber": "0101234567", "Email": null, "PhysicalAddress": null },
             { "Id": "2", "Name": "A2", "PhoneNumber": "0101234567", "Email": null, "PhysicalAddress": null } ]"""
    match fromJson duplicatePhones with
    | Error (PersistenceError _) -> printfn "[PASS] Duplicate phones in file return PersistenceError"
    | _ -> printfn "[FAIL] Duplicate phones in file return PersistenceError"

    // 8. Old files without PhysicalAddress/IsFavorite still load with defaults
    match fromJson """[ { "Id": "1", "Name": "Old", "PhoneNumber": "0101234567", "Email": null } ]""" with
    | Ok s when s.Items.[0].PhysicalAddress = None && not s.Items.[0].IsFavorite ->
        printfn "[PASS] Missing optional fields load with defaults"
    | _ -> printfn "[FAIL] Missing optional fields load with defaults"

    // 9. Search contacts by name and phone
    let checkSearch label cond =
        if cond then printfn "[PASS] %s" label else printfn "[FAIL] %s" label

    checkSearch "Search All returns all contacts" ((searchContacts All updatedStore).Length = 1)
    checkSearch "Search ByName trims and ignores case" ((searchContacts (ByName "  rob  ") updatedStore).Length = 1)
    checkSearch "Search ByName empty returns all" ((searchContacts (ByName "") updatedStore).Length = 1)
    checkSearch "Search ByName no match returns empty" ((searchContacts (ByName "nobody") updatedStore).Length = 0)
    checkSearch "Search ByPhone partial digits matches" ((searchContacts (ByPhone "9999") updatedStore).Length = 1)
    checkSearch "Search ByPhone null safely returns all" ((searchContacts (ByPhone null) updatedStore).Length = 1)
    checkSearch "Search ByEmail ignores case" ((searchContacts (ByEmail "ROBERT@GMAIL") updatedStore).Length = 1)
    checkSearch "Search ByEmail no match returns empty" ((searchContacts (ByEmail "yahoo") updatedStore).Length = 0)

    // 10. Sort contacts
    let withExtra =
        match addContact { Name = "Zara"; PhoneNumber = "01055556666"; Email = None; PhysicalAddress = None } updatedStore with
        | Ok s ->
            match addContact { Name = "adam"; PhoneNumber = "01077778888"; Email = None; PhysicalAddress = None } s with
            | Ok s2 -> s2
            | Error _ -> s
        | Error _ -> updatedStore

    let namesOf (arr: Contact array) = arr |> Array.map (fun c -> c.Name)
    checkSearch "Sort Default keeps insertion order" (namesOf (sortContacts Default withExtra.Items) = [| "Robert"; "Zara"; "adam" |])
    checkSearch "Sort NewestFirst reverses order" (namesOf (sortContacts NewestFirst withExtra.Items) = [| "adam"; "Zara"; "Robert" |])
    checkSearch "Sort NameAsc sorts A-Z case-insensitively" (namesOf (sortContacts NameAsc withExtra.Items) = [| "adam"; "Robert"; "Zara" |])
    checkSearch "Sort NameDesc sorts Z-A case-insensitively" (namesOf (sortContacts NameDesc withExtra.Items) = [| "Zara"; "Robert"; "adam" |])

    // 11. Favorites support
    let robertId = withExtra.Items.[0].Id
    match toggleFavorite (Id robertId) withExtra with
    | Ok favStore ->
        checkSearch "toggleFavorite marks contact as favorite" favStore.ById.[robertId].IsFavorite
        match replaceContact (Id robertId) { Name = "Bobby"; PhoneNumber = "01099998888"; Email = Some "robert@gmail.com"; PhysicalAddress = Some "Dokki, Giza" } favStore with
        | Ok editedFav ->
            checkSearch "replaceContact preserves IsFavorite=true" editedFav.ById.[robertId].IsFavorite
            let cleared = unfavoriteAll editedFav
            checkSearch "unfavoriteAll clears all favorites" (cleared.Items |> Array.forall (fun c -> not c.IsFavorite))
        | Error _ -> checkSearch "replaceContact preserves IsFavorite=true" false
    | Error _ -> checkSearch "toggleFavorite marks contact as favorite" false

    // 12. Trash persistence, 30-day retention, and restore
    let now = DateTimeOffset(2026, 12, 17, 12, 0, 0, TimeSpan.Zero)
    let sampleC = withExtra.Items.[0]
    let freshTrash = { Contact = sampleC; DeletedAt = now.AddDays(-29.0) }
    let expiredTrash = { Contact = { sampleC with Id = "expired"; PhoneNumber = "01000000001" }; DeletedAt = now.AddDays(-30.0) }
    let kept, changed = purgeExpiredTrash now [| freshTrash; expiredTrash |]
    checkSearch "purgeExpiredTrash drops >=30 day entries and keeps <30 days" (changed && kept.Length = 1 && kept.[0].Contact.Id = sampleC.Id)

    let trashJson = trashToJson kept
    match trashFromJson trashJson with
    | Ok reloaded -> checkSearch "trash JSON round-trip preserves TrashedContact" (reloaded = kept)
    | Error _ -> checkSearch "trash JSON round-trip preserves TrashedContact" false

    let afterDelete = deleteContactsByIds (Set.ofList [ sampleC.Id ]) withExtra
    checkSearch "deleteContactsByIds removes targeted contacts" (afterDelete.Items.Length = withExtra.Items.Length - 1)

    match restoreContact sampleC afterDelete with
    | Ok restored ->
        checkSearch "restoreContact restores contact with original ID" (Map.containsKey sampleC.Id restored.ById)
        checkSearch "restoreContact rejects duplicate phone" (Result.isError (restoreContact sampleC restored))
    | Error _ -> checkSearch "restoreContact restores contact with original ID" false

    // 13. CSV formatting and JSON import parsing
    let csvContact =
        { Id = "id-1"
          Name = "Ali, \"Jr\""
          PhoneNumber = "01012345678"
          Email = Some "ali@gmail.com"
          PhysicalAddress = Some "Line1\nLine2"
          IsFavorite = true }
    let csv = toCsv [| csvContact |]
    checkSearch "toCsv escapes commas, quotes, and newlines" (csv.Contains("\"Ali, \"\"Jr\"\"\"") && csv.Contains("\"Line1\nLine2\"") && csv.Contains(",true"))

    let importJson =
        """[ { "Id": "old-id-ignored", "Name": "Nour", "PhoneNumber": "01122334455", "Email": null, "PhysicalAddress": "Cairo", "IsFavorite": true },
             { "Name": "Hana", "PhoneNumber": "01122334466", "Email": null } ]"""
    match importEntriesFromJson importJson with
    | Ok entries ->
        checkSearch "importEntriesFromJson reads entries even if Id is ignored/missing" (entries.Length = 2 && entries.[0].Data.Name = "Nour" && entries.[0].IsFavorite && entries.[1].Data.Name = "Hana")
        let importedStore, summary = importContacts false entries afterDelete
        checkSearch "importContacts imports valid entries with fresh IDs and skips none" (summary.ImportedCount = 2 && summary.SkippedCount = 0 && importedStore.Items.Length = afterDelete.Items.Length + 2)
        let dupEntries =
            [| { Data = { Name = "Dup Phone"; PhoneNumber = "01122334455"; Email = None; PhysicalAddress = None }; IsFavorite = false }
               { Data = { Name = "X"; PhoneNumber = "12"; Email = None; PhysicalAddress = None }; IsFavorite = false }
               { Data = { Name = "Valid Fresh"; PhoneNumber = "01199887766"; Email = Some "fresh@gmail.com"; PhysicalAddress = None }; IsFavorite = false } |]
        let forcedStore, dupSummary = importContacts true dupEntries importedStore
        checkSearch "importContacts skips invalid/duplicate entries, returns summary, and applies forceFavorite" (
            dupSummary.ImportedCount = 1
            && dupSummary.SkippedCount = 2
            && dupSummary.Errors.Length = 2
            && forcedStore.ByPhone.["01199887766"].IsFavorite)
    | Error _ -> checkSearch "importEntriesFromJson reads entries even if Id is ignored/missing" false