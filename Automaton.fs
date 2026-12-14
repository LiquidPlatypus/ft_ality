module Logic

    type Automaton = {
        transitions : (int * string * int) list // (start state : int *  token : string * res state : int)
        finals      : (int * string) list       // (res state : int * hit name : string)
        nextState   : int                       // (next free state : int)
    }

    let empty = { transitions = []; finals = []; nextState = 1 }

    let insertMove (auto : Automaton) (move : string list) : Automaton =
        let str_tokens : string = move.[0]
        let name : string = move.[1]

        let tmp : string = str_tokens.Replace(" ", "")
        let tokens : string list = tmp.Split ',' |> List.ofArray

        let step (a : Automaton, current : int) (token : string) =
            match List.tryFind (fun (from, sym, _) -> from = current && sym = token) a.transitions with
            | Some (_, _, next) -> (a, next)
            | None ->
                let created = a.nextState
                let a' =
                    { a with
                        transitions = (current, token, created) :: a.transitions
                        nextState   = created + 1 }
                (a', created)

        let (built, lastState) = List.fold step (auto, 0) tokens
        { built with finals = (lastState, name) :: built.finals }

    let train (moves : string list list) : Automaton =
        List.fold insertMove empty moves

    let rec run (auto : Automaton) (state : int) (key_map : (string * string) list) (listen : unit -> string) : int =
        let nextOf (auto : Automaton) (state : int) (symbol : string) : int option =
            match List.tryFind (fun (from, sym, _) -> from = state && sym = symbol) auto.transitions with
            | Some (_, _, next) -> Some next
            | None -> None

        let movesAt (auto : Automaton) (state : int) =
            auto.finals
            |> List.filter (fun (s, _) -> s = state)
            |> List.map snd

        let tokenOf (key : string) : string option =
            match List.tryFind (fun (k, _) -> k = key) key_map with
            | Some (_, token) -> Some token
            | None -> None

        match listen () with
        | "Escape" -> 0
        | key ->
            match tokenOf key with
            | None -> run auto state key_map listen
            | Some token ->
                let newState =
                    match nextOf auto state token with
                    | Some next -> next
                    | None ->
                        printfn "---"
                        match nextOf auto 0 token with
                        | Some next -> next
                        | None -> 0
                printfn "%A" (movesAt auto newState)
                run auto newState key_map listen