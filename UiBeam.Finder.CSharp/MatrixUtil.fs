namespace UiBeam.Finder.CSharp

module MatrixUtil =
    
    // F# のタプルを C# の struct タプルに変換
    let internal toCsTuple ((a, b) : int*int) =
        struct (a, b)

    // C# の struct タプルを F# のタプルに変換
    let internal toTuple (struct(a, b): struct(int*int)) =
        (a, b)

    // 文字列マトリックスを F# 向けから C# 向けに変換
    let internal toCsMatrix (matrix: ((int*int) list) list) =
        matrix
        |> List.map (fun l -> l |> List.map toCsTuple |> List.toArray)
        |> List.toArray

    // 文字列マトリックスを C# 向けから F# 向けに変換
    let internal toFsMatrix (matrix: (struct(int*int) array) array) =
        matrix 
        |> Array.map (fun l -> l |> Array.map toTuple |> Array.toList)
        |> Array.toList
