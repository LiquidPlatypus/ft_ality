Pervasives → FSharp.Core.Operators, déjà disponible sans rien écrire (exit, fst, not, failwith...).\
List → le module List de F#. Presque pareil, sauf fold_left qui devient List.fold.\
String → le module String de F#, plus les méthodes .NET sur les chaînes (s.Split, s.Trim()).\
Sys → System.Environment.GetCommandLineArgs() pour les arguments, et System.IO.File.ReadLines pour lire un fichier ligne par ligne (paresseux, donc OK pour le traitement « online »).\
Sdl, Sdlevent, Sdlkey → pour la partie obligatoire, System.Console.ReadKey(true). Le ConsoleKeyInfo renvoyé remplace l'événement, et ConsoleKey remplace les codes de touches. SDL ne revient que pour les bonus (fenêtre, manette).\