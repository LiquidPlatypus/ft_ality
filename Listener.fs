module Listener

    // Make a map with key from keyboard for the key in map and tokens for the value in map
	// [..] to D1 or D2... and Up, Down, Left, Right to W, S, A, D
    let mapping_key (tokens : string list) : (string * string) list =
        let rec build_keys (remaining_tokens : string list) (d_codes : string list) : string list =
            match remaining_tokens, d_codes with
            | [], _ -> []
            | token :: rest_tokens, d :: rest_d when token.Length >= 2 && token.[0] = '[' && token.[token.Length - 1] = ']' ->
                d :: build_keys rest_tokens rest_d
            | token :: rest_tokens, _ ->
                let mapped =
                    match token with
                    | "Up" -> "W"
                    | "Down" -> "S"
                    | "Left" -> "A"
                    | "Right" -> "D"
                    | _ -> ""
                mapped :: build_keys rest_tokens d_codes

        let key : string list = build_keys tokens ["D1"; "D2"; "D3"; "D4"; "D5"; "D6"]
        let key_map : (string * string) list = List.zip key tokens
        key_map

    // Func for listening input
    let listening  () : string =
        let input = System.Console.ReadKey true
        let key : string = sprintf "%A" input.Key
        key

    // Func for translate user input to alphabet