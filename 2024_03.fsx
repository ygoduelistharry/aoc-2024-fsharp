open System
open System.Text

#load "_aoc.fsx"
let year = 2024
let day = 3

let input =
    match _aoc.GetInput year day with
    | Ok input -> input
    | Error err -> failwithf "Input error: %A" err


[<Struct>]
type ParserState =
    | NotReading
    | ReadingBeforeComma
    | ReadingAfterComma

[<Struct>]
type InstructionData =
    | NumberPair of int * int
    | Enabled
    | Disabled

[<Struct>]
type Instruction = { Index: int; Data: InstructionData }

let ExtractNumbersFromString (s: string) =
    let mutable i = 0
    let mutable state = NotReading
    let nList = ResizeArray<Instruction> 3000
    let n1 = StringBuilder 6
    let n2 = StringBuilder 6

    while i < s.Length do
        match state with
        | NotReading ->
            if s[i - 3 .. i] = "do()" then
                nList.Add { Index = i; Data = Enabled }
            elif s[i - 6 .. i] = "don't()" then
                nList.Add { Index = i; Data = Disabled }
            elif s[i - 3 .. i] = "mul(" then
                state <- ReadingBeforeComma
                n1.Length <- 0
                n2.Length <- 0
        | ReadingBeforeComma ->
            match s[i] with
            | ',' -> state <- ReadingAfterComma
            | _ ->
                if Char.IsNumber s[i] then
                    n1.Append(s[i]) |> ignore
                else
                    state <- NotReading
        | ReadingAfterComma ->
            match s[i] with
            | ')' ->
                if n2.Length > 0 then
                    nList.Add
                        { Index = i
                          Data = NumberPair(n1 |> string |> int, n2 |> string |> int) }

                    state <- NotReading
            | _ ->
                if Char.IsNumber s[i] then
                    n2.Append(s[i]) |> ignore
                else
                    state <- NotReading

        i <- i + 1

    nList



let SolvePart1 (input: string[]) =
    input
    |> Array.reduce (fun concat sb -> concat + sb)
    |> ExtractNumbersFromString
    |> Seq.fold
        (fun acc instruction ->
            match instruction.Data with
            | NumberPair(n1, n2) -> acc + n1 * n2
            | _ -> acc)
        0


let SolvePart2 (input: string[]) =
    input
    |> Array.reduce (fun concat sb -> concat + sb)
    |> ExtractNumbersFromString
    |> Seq.fold
        (fun (acc, mult) instruction ->
            // let mutable e 1

            match instruction.Data with
            | NumberPair(n1, n2) -> acc + n1 * n2 * mult, mult
            | Enabled -> acc, 1
            | Disabled -> acc, 0)
        (0, 1)
    |> fst


let ans1 = SolvePart1 input |> string
let ans2 = SolvePart2 input |> string
Console.WriteLine $"The answer to part 1 is {ans1}"
Console.WriteLine $"The answer to part 2 is {ans2}"
