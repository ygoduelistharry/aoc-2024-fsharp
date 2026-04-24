open System

#load "_aoc.fsx"
let year = 2024
let day = 2

let input =
    match _aoc.GetInput year day with
    | Ok input -> input
    | Error err -> failwithf "Input error: %A" err



let SafetyCheck (levels: int[]) =
    let rec compare i lastDiff =
        if i = 1 then
            compare 2 (levels[1] - levels[0])
        elif i >= levels.Length then
            true
        else
            let currDiff = levels[i] - levels[i - 1]

            if lastDiff * currDiff <= 0 || Math.Abs currDiff > 3 || Math.Abs lastDiff > 3 then
                false
            else
                compare (i + 1) currDiff

    compare 1 0

let RemoveElementAt (arr: 'a[]) i =
    Array.append arr[0 .. i - 1] arr[i + 1 ..]


let SafetyCheckWithDampener (levels: int[]) =
    let rec check irem =
        if irem >= levels.Length then false
        elif SafetyCheck(RemoveElementAt levels irem) then true
        else check (irem + 1)

    check 0


let ProcessInput (input: string[]) check =
    input
    |> Array.map (fun s -> s.Split ' ' |> Array.map int |> check |> (fun safe -> if safe then 1 else 0))
    |> Array.sum



let SolvePart1 (input: string[]) = ProcessInput input SafetyCheck

let SolvePart2 (input: string[]) =
    ProcessInput input SafetyCheckWithDampener


let ans1 = SolvePart1 input |> string
let ans2 = SolvePart2 input |> string
Console.WriteLine $"The answer to part 1 is {ans1}"
Console.WriteLine $"The answer to part 2 is {ans2}"
