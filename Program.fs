[<EntryPoint>]
let main (argv) : int =
    if argv.Length = 1 then
        let filePath = argv.[0]

        if System.IO.File.Exists(filePath) then
            let lines = System.IO.File.ReadAllLines(filePath) |> List.ofArray
            let moves = Parsing.retrieveMoves lines
            let alphabet = Parsing.retrieveAlphabet moves

            match Parsing.parseAlphabet alphabet |> Result.bind (Parsing.checkCombos moves) with
            | Error msg -> eprintfn "Error: %s" msg
            | Ok alphabet ->
                let key_map = Key.mapping_key(alphabet)

                let rec automaton (buffer : string list) : int =
                    let tokenOf key =
                        key_map
                        |> List.tryFind (fun (k, _) -> k = key)
                        |> Option.map snd

                    let movesFor tokens =
                        let target = String.concat ", " tokens
                        moves |> List.choose (function
                            | [seq; move] when seq = target -> Some move
                            | _ -> None)

                    match Key.listening() with
                    | "Escape" -> 0
                    | "R" ->
                        printfn "Input cleared"
                        automaton(List.empty)
                    | key ->
                        match tokenOf key with
                        | None -> automaton(buffer)
                        | Some token ->
                            let newBuffer = buffer @ [token]
                            printfn "%A" newBuffer
                            printfn "%A" (movesFor newBuffer)
                            automaton(newBuffer)

                printfn "%d" (automaton List.empty)
        else
            eprintfn "Error: the file %s does not exist." filePath
    else
        eprintfn "Please provide a grammar file.\n  ex: \"./ft_ality 'file.gmr'\"\n"
    0

// [<EntryPoint>]
// let main (argv) : int =
//     if argv.Length = 1 then
//         let filePath = argv.[0]

//         if System.IO.File.Exists(filePath) then
//             let lines = System.IO.File.ReadAllLines(filePath) |> List.ofArray
//             let moves : string list list = Parsing.retrieveMoves lines // map2 token to movement
//             let alphabet : string list = Parsing.retrieveAlphabet moves
//             let key_map : (string * string) list = Key.mapping_key(alphabet) // map1 keyboard to token
//             let auto : Logic.Automaton = Logic.train moves
//             let result_states : int = Logic.run auto 0 key_map
//             printf "end state : %d" result_states
//         else
//             eprintfn "Error: the file %s does not exist." filePath

//     else
//         eprintfn "Please provide a grammar file.\n  ex: \"./ft_ality 'file.gmr'\"\n"
//     0