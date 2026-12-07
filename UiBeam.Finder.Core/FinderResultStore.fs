namespace UiBeam.Finder.Core

open System
open System.IO
open System.Text
open System.Text.Encodings.Web
open System.Text.Json
open System.Text.Unicode

module FinderResultStore =
    
    let save (filePath: string) (textCharsMatrix: char[][]) (uiBeamsList: ((int*int) list) list) =
        let data: FinderResultData = {
                FormatId = "UiBeam.Finder.FinderResultStore"
                FormatVersion = "1.0"
                Timestamp = DateTime.Now.ToString("o")
                TextCharacterMatrix = textCharsMatrix
                UiBeamsList = uiBeamsList
            }

        let option = new JsonSerializerOptions()
        option.Encoder <- JavaScriptEncoder.Create(UnicodeRanges.All)
        option.WriteIndented <- true
        let json = JsonSerializer.Serialize(data, option)
        File.WriteAllText(filePath, json, Encoding.UTF8)

    let read (filePath: string) =
        let content = File.ReadAllText(filePath, Encoding.UTF8)
        let option = new JsonSerializerOptions()
        option.Encoder <- JavaScriptEncoder.Create(UnicodeRanges.All)
        option.WriteIndented <- true
        let data = JsonSerializer.Deserialize<FinderResultData>(content, option)
        data
