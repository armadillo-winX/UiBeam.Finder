namespace UiBeam.Finder.Core

open System.Text.Json.Serialization

[<CLIMutable>]
type FinderResultSnapshot = {
    [<JsonPropertyName("formatID")>] FormatId: string
    [<JsonPropertyName("formatVersion")>] FormatVersion: string
    [<JsonPropertyName("timestamp")>] Timestamp: string
    [<JsonPropertyName("charMatrix")>] TextCharacterMatrix: char[][]
    [<JsonPropertyName("uiBeamsList")>] UiBeamsList: ((int*int) list) list
}