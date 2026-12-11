namespace UiBeam.Finder.CSharp

type CoreFinderResult = UiBeam.Finder.Core.FinderResult

type CoreFinderResultSnapshot = UiBeam.Finder.Core.FinderResultSnapshot

module CoreFinderResultSnapshotStore = UiBeam.Finder.Core.FinderResultSnapshotStore

[<AbstractClass; Sealed>]
type FinderResultSnapshotStore() =
    
    static member Save(filePath: string, result: FinderResult) =
        
        let uiBeamsList = result.UiBeamsList |> MatrixUtil.toFsMatrix
        
        { 
            CoreFinderResult.TextCharacterMatrix = result.TextCharacterMatrix
            CoreFinderResult.UiBeamsList = uiBeamsList 
        }
        |> CoreFinderResultSnapshotStore.save filePath

    static member Read(filePath: string) =
        match filePath |> CoreFinderResultSnapshotStore.read with
        | Ok r ->
            {
                FinderResult.TextCharacterMatrix = r.TextCharacterMatrix
                FinderResult.UiBeamsList = r.UiBeamsList |> MatrixUtil.toCsMatrix
            }
        | Error e ->
            failwithf "ファイル '%s' が不正です。" filePath