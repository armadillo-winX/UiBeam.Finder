namespace UiBeam.Finder.CSharp

module CoreTextMatrix = UiBeam.Finder.Core.TextMatrix

[<AbstractClass; Sealed>]
type TextMatrix() =
    
    static member ToCharMatrix(text: string): char[][] =
        match Option.ofObj text with
        | Some t ->
            t |> CoreTextMatrix.toCharMatrix
        | None ->
            Array.empty<char[]>