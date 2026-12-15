module StoreContoller.Store

open System.IO
open System.Text.Json
open ContactStoreTypes


let private jsonOptions = JsonSerializerOptions(WriteIndented = true)

let buildStore (contacts: Contact array) : ContactStore = {
    ById = contacts |> Array.map (fun c -> c.Id, c) |> Map.ofArray
    ByPhone = contacts |> Array.map (fun c -> c.PhoneNumber, c) |> Map.ofArray
    Items = contacts
}


