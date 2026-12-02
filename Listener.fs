module Listener
open System
// open System.Text

    // let mutable input = Unchecked.defaultof<ConsoleKeyInfo>

    // Func for listening input
    let listening  () : string =
        let input = Console.ReadKey true
        let key : string = sprintf "%A" input.Key
        key

    // Func for translate user input to alphabet