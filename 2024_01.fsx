open System

#load "_aoc.fsx"
let year = 2024
let day = 1

let input =
    match _aoc.GetInput year day with
    | Ok input -> input
    | Error err -> failwithf "Input error: %A" err



let lhs = input |> Array.map (fun s -> s[0..5] |> int) |> Array.sort
let rhs = input |> Array.map (fun s -> s[s.Length - 5 ..] |> int) |> Array.sort


let SolvePart1 (input: string[]) =
    Array.map2 (fun x y -> Math.Abs(x - y: int)) lhs rhs |> Array.sum

let rec SimScore li ri acc =
    if li < lhs.Length && ri < rhs.Length then
        if lhs[li] = rhs[ri] then
            SimScore li (ri + 1) (acc + rhs[ri])
        elif lhs[li] > rhs[ri] then
            SimScore li (ri + 1) acc
        else
            SimScore (li + 1) ri acc
    else
        acc

let SolvePart2 (input: string[]) = SimScore 0 0 0



let ans1 = SolvePart1 input |> string
let ans2 = SolvePart2 input |> string
Console.WriteLine $"The answer to part 1 is {ans1}"
Console.WriteLine $"The answer to part 2 is {ans2}"
