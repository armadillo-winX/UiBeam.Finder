namespace UiBeam.Finder.CSharp

module CoreFinderResultReportGenerator = UiBeam.Finder.Core.FinderResultReportGenerator

[<AbstractClass; Sealed>]
type FinderResultReportGenerator() =
    
    static member Generate(filePath: string, finderResult: FinderResult) =
        
        let uiBeamsList = finderResult.UiBeamsList |> MatrixUtil.toFsMatrix
        
        { 
            CoreFinderResult.TextCharacterMatrix = finderResult.TextCharacterMatrix
            CoreFinderResult.UiBeamsList = uiBeamsList 
        }
        |> CoreFinderResultReportGenerator.generate filePath