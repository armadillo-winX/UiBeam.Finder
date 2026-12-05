namespace UiBeam.Finder.CSharp

[<AbstractClass; Sealed>]
type Finder() =
    static member Start(charMatrix: char[][]) =
        let finder = new UiBeam.Finder.Core.Finder(charMatrix)
        finder.start() |> MatrixUtil.toCsMatrix
