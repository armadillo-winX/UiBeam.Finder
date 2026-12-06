namespace UiBeam.Finder.CSharp

module CoreUiBeamFinder = UiBeam.Finder.Core.UiBeamFinder

[<AbstractClass; Sealed>]
type UiBeamFinder() =
    static member Start(charsMatrix: char[][]) =
        charsMatrix |> CoreUiBeamFinder.start |> MatrixUtil.toCsMatrix
