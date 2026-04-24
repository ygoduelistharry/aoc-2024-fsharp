open System

#load "_aoc.fsx"
let year = 2024
let day = 1

let input =
    match _aoc.GetInput year day with
    | Ok input -> input
    | Error err -> failwithf "Input error: %A" err

let rows = input.Length
let cols = input[0].Length

let coords =
    [| for r in 0 .. (rows - 1) do
           for c in 0 .. (cols - 1) do
               r, c |]




let SolvePart1 (input: string[]) = 0


let SolvePart2 (input: string[]) = 0




let ans1 = SolvePart1 input |> string
let ans2 = SolvePart2 input |> string
Console.WriteLine $"The answer to part 1 is {ans1}"
Console.WriteLine $"The answer to part 2 is {ans2}"
