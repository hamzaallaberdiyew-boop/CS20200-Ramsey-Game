let allEdges = [
    (1,2); (1,3); (1,4); (1,5); (1,6);
      (2,3); (2,4); (2,5); (2,6);
      (3,4); (3,5); (3,6);
      (4,5); (4,6);
      (5,6)
]

let change (a, b) =
    if a < b then (a, b)
    else (b, a)

let mutable userEdges : (int * int) list = []
let mutable computerEdges : (int * int) list = []
let mutable remaining = allEdges

let hasTriangle edges = 
    let mutable found = false
    let mutable result = (0, 0, 0)
    for i in 1..6 do
        for j in i+1..6 do
            for k in j+1..6 do
                let e1 = change (i, j)
                let e2 = change (j, k)
                let e3 = change (i, k)
                if List.contains e1 edges &&
                   List.contains e2 edges &&
                   List.contains e3 edges then
                    found <- true
                    result <- (i, j, k)
    if found then Some result
    else None

let printState () =
    printfn ""
    printfn "------------- CURRENT GAME STATE ---------------"
    printfn "--- User lines: %A" userEdges
    printfn "    Computer lines: %A" computerEdges
    printfn "    Remaining edges: %A ---" remaining
    printfn "------------------------------------------------"
    printfn ""

let getUserMove () = 
    printf "It is your turn! Enter two dots to connect: > "
    let input = System.Console.ReadLine()
    let parts = input.Trim().Split(' ')
    if parts.Length <> 2 then
        None
    else
        let ok1, a = System.Int32.TryParse(parts.[0])
        let ok2, b = System.Int32.TryParse(parts.[1])
        if ok1 && ok2 && a >= 1 && a <= 6 && b >= 1 && b <= 6 && a <> b then
            Some (change (a, b))
        else
            None

let shuffle lst =
    let rng = System.Random()
    lst |> List.sortBy (fun _ -> rng.Next())

let getComputerMove () =
    let mutable safeMove = None
    let shuffled = shuffle remaining
    for edge in shuffled do
        if safeMove = None then
            let testEdges = edge :: computerEdges
            if hasTriangle testEdges = None then
                safeMove <- Some edge
    match safeMove with
    | Some edge -> edge
    | None -> List.head remaining

let rec userTurn() = 
    let move = getUserMove()
    match move with
    | None -> 
        printfn "Invalid input! Try again, enter two numbers like: 1 4"
        userTurn()
    |Some edge ->
        if List.contains edge remaining then 
            printfn ""
            printfn "---------- Checking move %A... -----------" edge
            userEdges <- edge :: userEdges
            remaining <- List.filter (fun e -> e <> edge) remaining
            match hasTriangle userEdges with 
            | Some (a, b, c) -> 
                printState()
                printfn "CAREFUL! You just formed triangle (%d, %d, %d)" a b c
                printfn "GAME OVER. The Computer wins!"
            | None ->
                printState ()
                if remaining = [] then
                    printfn "No moves left!"
                else
                    computerTurn ()
        else
            printfn "That edge is already taken! Try another one."
            userTurn ()
and computerTurn () = 
    System.Threading.Thread.Sleep(1000)
    let edge = getComputerMove ()
    printfn "Computer connects %A" edge
    computerEdges <- edge :: computerEdges
    remaining <- List.filter (fun e -> e <> edge) remaining
    match hasTriangle computerEdges with
    | Some (a, b, c) ->
        printState ()
        printfn "Computer formed triangle (%d, %d, %d)." a b c
        printfn "GAME OVER. You win!"
    | None ->
        printState ()
        userTurn ()

[<EntryPoint>]
let main argv =
    let mutable validInput = false
    while not validInput do
        printfn "Welcome to Ramsey's Game!"
        printfn "The goal is to avoid making a triangle with your lines."
        printfn "The player who completes a triangle LOSES!"
        printfn ""
        printf "Would you like to move first? (y/n): > "
        let choice = System.Console.ReadLine().Trim().ToLower()

        if choice = "y" || choice = "n" then
            validInput <- true
            userEdges <- []
            computerEdges <- []
            remaining <- allEdges
            printState ()
            if choice = "y" then
                printfn "You go first! Good luck!"
                printfn ""
                userTurn ()
            else
                printfn "Computer goes first!"
                printfn ""
                computerTurn ()
        else
            printfn "Invalid input! Please enter y or n."
            printfn "Try again..."
            System.Threading.Thread.Sleep(1000)
    0