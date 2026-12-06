namespace UiBeam.Finder.CSharp

module CoreTextMatrix = UiBeam.Finder.Core.TextMatrix

[<AbstractClass; Sealed>]
type TextMatrix() =
    
    static member ToCharMatrix((text: string)): char[][] =
        text |> CoreTextMatrix.toCharMatrix