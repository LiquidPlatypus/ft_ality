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
                let (key_map, listen) =
                    match Controller.initController () with
                    | Some sdl -> Controller.mapping_pad alphabet, (fun () -> Controller.listening sdl)
                    | None -> Key.mapping_key alphabet, Key.listening

                printfn "Training in current"
                let auto : Logic.Automaton = Logic.train moves
                printfn "Running the automaton :"
                let result_states : int = Logic.run auto 0 key_map listen
                printfn "end state : %d" result_states

        else
            eprintfn "Error: the file %s does not exist." filePath
    else
        eprintfn "Please provide a grammar file.\n  ex: \"./ft_ality 'file.gmr'\"\n"
    0
