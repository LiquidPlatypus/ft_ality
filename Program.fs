let from whom =
    sprintf "from %s" whom

[<EntryPoint>]
let main (argv) : int =
    if argv.Length = 1 then
        let filePath = argv.[0]

        if System.IO.File.Exists(filePath) then
            let lines = System.IO.File.ReadAllLines(filePath)

            for line in lines do
                printfn "%s" line

        else
            eprintfn "Error: the file %s does not exist." filePath

    else
        eprintfn "Please provide a grammar file.\n  ex: \"./ft_ality 'file.gmr'\"\n"
    0