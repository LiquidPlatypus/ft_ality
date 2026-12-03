module Parsing

let retrieveMoves file =
    let removedBlank = file |> List.filter (fun x -> not (System.String.IsNullOrWhiteSpace x))
    let moves = removedBlank |> List.map (fun x -> x.Split(';', System.StringSplitOptions.TrimEntries) |> List.ofArray)
    moves

let retrieveAlphabet (moves: string list list)=
    let tokens = moves |> List.map List.head
    let splitToken = tokens |> List.collect (fun x -> x.Split(',', System.StringSplitOptions.TrimEntries)|> List.ofArray)
    let individualToken = splitToken |> List.distinct
                                     |> List.map _.TrimStart('[')
                                     |> List.map _.TrimEnd(']')
    individualToken