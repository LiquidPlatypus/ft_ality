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
                let key_catched = Key.listening()
                if key_catched = "Escape" || key_catched = "R" then
                    if key_catched = "R" then
                        printfn "Input cleared"
                        automaton(List.empty)
                    else
                        0
                else
                    let token_catched : string =
                        match List.tryFind (fun (key, _) -> key = key_catched) key_map with
                        | Some (_, value) -> value
                        | None -> ""
                    if token_catched = "" then
                        automaton(buffer)
                    else
                        let new_buffer : string list = buffer @ [token_catched]
                        let find_moves : string list = 
                            let target : string = String.concat ", " new_buffer
                            let find : string list =
                                moves
                                |> List.choose (fun line ->
                                    match line with
                                    | [key; move] when key = target -> Some move
                                    | _ -> None
                                )
                            match find with
                            | [] -> List.empty
                            | _ -> find
                        printfn "%A" new_buffer
                        printfn "%A" find_moves
                        automaton(new_buffer)

            printfn "%d" (automaton(List.empty))
        else
            eprintfn "Error: the file %s does not exist." filePath

    else
        eprintfn "Please provide a grammar file.\n  ex: \"./ft_ality 'file.gmr'\"\n"
    0