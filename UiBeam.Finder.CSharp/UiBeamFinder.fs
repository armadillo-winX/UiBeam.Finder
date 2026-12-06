namespace UiBeam.Finder.CSharp

module CoreUiBeamFinder = UiBeam.Finder.Core.UiBeamFinder

[<AbstractClass; Sealed>]
type UiBeamFinder() =
    static member Start(charsMatrix: char[][]) =
        match Option.ofObj charsMatrix with
        | Some m ->
            m |> CoreUiBeamFinder.start |> MatrixUtil.toCsMatrix
        | None ->
            Array.empty
