module Parsing

let validDirections = set [ "Up"; "Down"; "Left"; "Right" ]
// Define what is a combo for the parsing.
let isCombo (line: string list) =
    (List.head line).Contains(",")


// Split each line.
let retrieveMoves file =
    let removedBlank = file |> List.filter (fun x -> not (System.String.IsNullOrWhiteSpace x))
    let moves = removedBlank |> List.map (fun x -> x.Split(';', System.StringSplitOptions.TrimEntries) |> List.ofArray)
    moves


// Retrieve all individual tokens (ex: "Up", "[MP]", ...).
let retrieveAlphabet (moves: string list list)=
    moves
    |> List.filter (not << isCombo)
    |> List.map List.head
    |> List.distinct


// Check if each combos use valid tokens.
let checkCombos (moves: string list list) (alphabet: string list) =
    let know = set alphabet
    let unknown =
        moves
        |> List.filter isCombo
        |> List.collect (fun l ->
            (List.head l).Split(',', System.StringSplitOptions.TrimEntries) |> List.ofArray)
        |> List.tryFind (fun t -> not (know.Contains t))
    match unknown with
    | Some t -> Error (sprintf "Token '%s' is used in a combo but never declared" t)
    | None -> Ok alphabet


// Check if alphabet is correctly formated.
let parseAlphabet (tokens: string list) =
    let isButton (token: string) =
        token.StartsWith("[") && token.EndsWith("]")

    let buttons    = tokens |> List.filter isButton
    let directions = tokens |> List.filter (not << isButton)

    match directions |> List.tryFind (fun d -> not (validDirections.Contains d)) with
    | Some bad -> Error (sprintf "Invalid direction: '%s'" bad)
    | None when buttons.Length > 6 ->
        Error (sprintf "Too many buttons: %d (max 6)" buttons.Length)
    | None -> Ok tokens