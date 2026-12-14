#nowarn "9"
module Controller


type Input =
    | Pressed of string
    | TriggerState of bool
    | Ignored
    | NoEvent


let initController () : Silk.NET.SDL.Sdl option =
    let sdl = Silk.NET.SDL.Sdl.GetApi()
    sdl.SetHint("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS", "1") |> ignore
    sdl.SetHint("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS", "1") |> ignore
    sdl.SetHint("SDL_JOYSTICK_RAWINPUT", "0") |> ignore
    sdl.SetHint("SDL_XINPUT_ENABLED", "1") |> ignore
    if sdl.Init(Silk.NET.SDL.Sdl.InitGamecontroller) < 0 || sdl.NumJoysticks() < 1 then
        None
    else
        let pad = sdl.GameControllerOpen 0
        Some sdl


let mapping_pad (tokens : string list) : (string * string) list =
    let rec build_keys (remaining_tokens : string list) (b_codes : string list) : string list =
        match remaining_tokens, b_codes with
        | [], _ -> []
        | token :: rest_tokens, b :: rest_b when token.Length >= 2 && token.[0] = '[' && token.[token.Length - 1] = ']' ->
            b :: build_keys rest_tokens rest_b
        | token :: rest_tokens, _ ->
            let mapped =
                match token with
                | "Up" -> "DpadUp"
                | "Down" -> "DpadDown"
                | "Left" -> "DpadLeft"
                | "Right" -> "DpadRight"
                | _ -> ""
            mapped :: build_keys rest_tokens b_codes

    let pad : string list = build_keys tokens ["A"; "B"; "X"; "Y"; "RB"; "RT"]
    List.zip pad tokens


let private buttonNames : (Silk.NET.SDL.GameControllerButton * string) list =
    [ Silk.NET.SDL.GameControllerButton.DpadUp, "DpadUp"
      Silk.NET.SDL.GameControllerButton.DpadDown, "DpadDown"
      Silk.NET.SDL.GameControllerButton.DpadLeft, "DpadLeft"
      Silk.NET.SDL.GameControllerButton.DpadRight, "DpadRight"
      Silk.NET.SDL.GameControllerButton.A, "A"
      Silk.NET.SDL.GameControllerButton.B, "B"
      Silk.NET.SDL.GameControllerButton.X, "X"
      Silk.NET.SDL.GameControllerButton.Y, "Y"
      Silk.NET.SDL.GameControllerButton.Rightshoulder, "RB"
      Silk.NET.SDL.GameControllerButton.Start, "Escape"]


let button_name (b : byte) : string =
    let button = enum<Silk.NET.SDL.GameControllerButton> (int b)
    buttonNames
    |> List.tryFind (fun (k, _) -> k = button)
    |> Option.map snd
    |> Option.defaultValue ""


let private poll (sdl : Silk.NET.SDL.Sdl) : Input =
    let ev = ref (Silk.NET.SDL.Event())
    if sdl.PollEvent(&ev.contents) = 0 then NoEvent
    else
        let t = ev.Value.Type
        if t = uint32 Silk.NET.SDL.EventType.Controllerbuttondown then
            Pressed (button_name ev.Value.Cbutton.Button)
        elif t = uint32 Silk.NET.SDL.EventType.Controlleraxismotion
             && enum<Silk.NET.SDL.GameControllerAxis> (int ev.Value.Caxis.Axis)
                = Silk.NET.SDL.GameControllerAxis.ControllerAxisTriggerright then
            TriggerState (ev.Value.Caxis.Value > 16000s)
        else Ignored


let listening (sdl : Silk.NET.SDL.Sdl) : string =
    let rec waitRelease () : unit =
        match poll sdl with
        | TriggerState false -> ()
        | NoEvent -> sdl.Delay 10u; waitRelease ()
        | _ -> waitRelease ()

    let rec loop () : string =
        match poll sdl with
        | Pressed name when name <> "" -> name
        | TriggerState true -> waitRelease (); "RT"
        | NoEvent -> sdl.Delay 10u; loop ()
        | _ -> loop ()

    loop ()