open System

#load "_aoc.fsx"
let year = 2024
let day = 4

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


let dirs = [| 1, 1; 1, 0; 1, -1; -1, 1; -1, 0; -1, -1; 0, 1; 0, -1 |]

let FindAllXMASAt (grid: string[]) coord =
    let rows = grid.Length
    let cols = grid[0].Length

    let rec CheckForXMAS (grid: string[]) c d char =
        let c2 = fst c + fst d, snd c + snd d
        // Console.WriteLine $"Checking direction {d}"

        if char = 4 then
            1
        elif fst c2 < 0 || snd c2 < 0 || fst c2 >= rows || snd c2 >= cols then
            0
        elif grid[fst c2][snd c2] = "XMAS"[char] then
            let ch = "XMAS"[char]
            // Console.WriteLine $"{grid[fst c2][snd c2]} should be {ch}"
            CheckForXMAS grid c2 d (char + 1)
        else
            0

    if grid[fst coord][snd coord] = 'X' then
        Seq.fold (fun acc dir -> acc + CheckForXMAS grid coord dir 1) 0 dirs
    else
        0


let CheckForCrossMASAt (grid: string[]) coord =
    let r, c = fst coord, snd coord
    let rows = grid.Length
    let cols = grid[0].Length

    if r < 1 || c < 1 || r >= rows - 1 || c >= cols - 1 || grid[r][c] <> 'A' then
        0
    else
        let corners =
            [| grid[r - 1][c - 1]
               grid[r - 1][c + 1]
               grid[r + 1][c + 1]
               grid[r + 1][c - 1] |]

        match corners with
        | [| 'M'; 'M'; 'S'; 'S' |] -> 1
        | [| 'S'; 'M'; 'M'; 'S' |] -> 1
        | [| 'S'; 'S'; 'M'; 'M' |] -> 1
        | [| 'M'; 'S'; 'S'; 'M' |] -> 1
        | _ -> 0


let SolvePart1 (input: string[]) =
    Seq.fold (fun acc coord -> acc + FindAllXMASAt input coord) 0 coords



let SolvePart2 (input: string[]) =
    Seq.fold (fun acc coord -> acc + CheckForCrossMASAt input coord) 0 coords




let ans1 = SolvePart1 input |> string
let ans2 = SolvePart2 input |> string
Console.WriteLine $"The answer to part 1 is {ans1}"
Console.WriteLine $"The answer to part 2 is {ans2}"
