namespace UiBeam.Finder.CSharp

open UiBeam.Finder.Core

[<AbstractClass; Sealed>]
type TextMatrix() =
    
    static member ToCharMatrix((text: string)): char[][] =
        text |> TextMatrix.toCharMatrix