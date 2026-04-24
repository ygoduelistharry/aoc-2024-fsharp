open System
open System.Collections.Generic

#load "_aoc.fsx"
let year = 2024
let day = 5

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



let ruleStrings, bookStrings =
    input
    |> Array.splitAt (Array.findIndex (fun (s: string) -> s.Contains ',') input)

let rules = Dictionary()

for rule in ruleStrings do
    let k = int rule[..1]
    let v = int rule[3..]

    if rules.TryAdd(k, ResizeArray<int>[v]) then
        ()
    else
        rules[k].Add v

let books = bookStrings |> Array.map (fun s -> s.Split ',' |> Array.map int)

let VerifyBook (book: int[]) =
    let rec iterate i =
        if i >= book.Length then
            true
        elif (Set.intersect (set book[.. i - 1]) (set rules[book[i]])).Count > 0 then
            false
        else
            iterate (i + 1)

    iterate 1


let SortBook (book: int[]) =
    book
    |> Array.sortWith (fun a b ->
        if rules[a].Contains b then -1
        elif rules[b].Contains a then 1
        else 0)


let SolvePart1 (input: string[]) =
    books
    |> Array.filter (fun book -> VerifyBook book)
    |> Array.fold (fun acc book -> acc + book[book.Length / 2]) 0


let SolvePart2 (input: string[]) =
    books
    |> Array.filter (fun book -> VerifyBook book = false)
    |> Array.map SortBook
    |> Array.fold (fun acc book -> acc + book[book.Length / 2]) 0




let ans1 = SolvePart1 input |> string
let ans2 = SolvePart2 input |> string
Console.WriteLine $"The answer to part 1 is {ans1}"
Console.WriteLine $"The answer to part 2 is {ans2}"
