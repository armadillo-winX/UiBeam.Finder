namespace UiBeam.Finder.CSharp

type FinderResult() =

    member val TextCharacterMatrix: char array array

    member val UiBeamsList: (struct(int*int) array) array