[<EntryPoint>]
let main (argv) : int =
    if argv.Length = 1 then
        let filePath = argv.[0]

        if System.IO.File.Exists(filePath) then
            let lines = System.IO.File.ReadAllLines(filePath) |> List.ofArray
            let moves = Parsing.retrieveMoves lines // map2 token to movement
            let alphabet = Parsing.retrieveAlphabet moves
            let key_map = Key.mapping_key(alphabet) // map1 keyboard to token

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

            printfn "%d" (automaton(List.empty))
        else
            eprintfn "Error: the file %s does not exist." filePath

    else
        eprintfn "Please provide a grammar file.\n  ex: \"./ft_ality 'file.gmr'\"\n"
    0