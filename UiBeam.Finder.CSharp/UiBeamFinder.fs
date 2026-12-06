namespace UiBeam.Finder.CSharp

open UiBeam.Finder.Core

[<AbstractClass; Sealed>]
type UiBeamFinder() =
    static member Start(charsMatrix: char[][]) =
        charsMatrix |> UiBeamFinder.start |> MatrixUtil.toCsMatrix
