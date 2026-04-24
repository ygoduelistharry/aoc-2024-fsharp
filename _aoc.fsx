open System
open System.IO
open System.Net.Http

let ValidDate year day =
    if year < 2015 then
        Error "AoC did not exist before 2015!"

    elif day < 1 || day > 25 then
        Error "Please select a valid day in December (between 1 and 25)"

    elif DateTime(year, 12, day) > DateTime.UtcNow then
        Error "This puzzle has not been relased yet!"

    else
        Ok()


let GetInput year day =
    match ValidDate year day with
    | Error dateErr -> Error dateErr
    | Ok() ->
        let paddedDay = if day < 10 then "0" + day.ToString() else day.ToString()
        let filepath = Directory.GetCurrentDirectory() + $"\\inputs\\{year}_{paddedDay}"

        let inputWasCached = File.Exists filepath

        let mutable data: string = null

        if inputWasCached then
            data <- File.ReadAllText filepath
            Console.WriteLine data
            Console.WriteLine "Input already downloaded! Data read from cache"

        else
            use aocClient = new HttpClient(BaseAddress = Uri "https://adventofcode.com")

            let aocSessionToken = Environment.GetEnvironmentVariable "AOC_SESSION"
            aocClient.DefaultRequestHeaders.Add("Cookie", $"session={aocSessionToken}")

            aocClient.DefaultRequestHeaders.UserAgent.ParseAdd "ygoduelistharry_at_gmail_dot_com on Github"

            Console.WriteLine "Retrieving data from AoC..."

            let request = aocClient.GetStringAsync $"{year}/day/{day}/input"
            data <- (task { return! request }).Result
            File.WriteAllText(filepath, data)
            Console.WriteLine data

        data.Split('\n', StringSplitOptions.RemoveEmptyEntries) |> Ok
