namespace UiBeam.Finder.CSharp

[<AbstractClass; Sealed>]
type UiBeamFinder() =
    static member Start(charMatrix: char[][]) =
        let finder = new UiBeam.Finder.Core.UiBeamFinder(charMatrix)
        finder.start() |> MatrixUtil.toCsMatrix
