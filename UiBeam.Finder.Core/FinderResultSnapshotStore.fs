namespace UiBeam.Finder.Core

open System
open System.IO
open System.Text
open System.Text.Encodings.Web
open System.Text.Json
open System.Text.Unicode

module FinderResultSnapshotStore =

    type FormatError =
        | InvalidIdentifier

    [<Literal>]
    let private DefaultFormatId = "UiBeam.Finder.FinderResultStore"

    [<Literal>]
    let private DefaultExtension = ".uibfr"
    
    let save (filePath: string) (result: FinderResult) =
        let data: FinderResultSnapshot = {
                FormatId = DefaultFormatId
                FormatVersion = "1.0"
                Timestamp = DateTime.Now.ToString("o")
                TextCharacterMatrix = result.TextCharacterMatrix
                UiBeamsList = result.UiBeamsList
            }

        // ファイル拡張子の正規化
        let normalizedFilePath =
            if Path.GetExtension(filePath) <> DefaultExtension then
                Path.ChangeExtension(filePath, DefaultExtension)
            else
                filePath

        let option = new JsonSerializerOptions()
        option.Encoder <- JavaScriptEncoder.Create(UnicodeRanges.All)
        option.WriteIndented <- true
        let json = JsonSerializer.Serialize(data, option)
        File.WriteAllText(normalizedFilePath, json, Encoding.UTF8)

    let read (filePath: string): Result<FinderResult, FormatError> =
        let content = File.ReadAllText(filePath, Encoding.UTF8)
        let option = new JsonSerializerOptions()
        option.Encoder <- JavaScriptEncoder.Create(UnicodeRanges.All)
        option.WriteIndented <- true
        let data = JsonSerializer.Deserialize<FinderResultSnapshot>(content, option)
        if data.FormatId = DefaultFormatId then
            Ok {
                TextCharacterMatrix = data.TextCharacterMatrix
                UiBeamsList = data.UiBeamsList
            }
        else
            Error FormatError.InvalidIdentifier
