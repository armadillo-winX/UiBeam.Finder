namespace UiBeam.Finder.CSharp

[<CLIMutableAttribute>]
type FinderResult = {
    TextCharacterMatrix: char[][]
    UiBeamsList: (struct(int*int) array) array
    }