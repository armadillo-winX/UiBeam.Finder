namespace UiBeam.Finder.Core

open System
open System.Text
open System.IO

module FinderResultReportGenerator =

    // その文字の座標が "ういビーム" の文字座標のどれかに引っかかるかを調べます
    let rec private isUiBeam (uibeamList: (int*int) list list) (uibeamIndex: int) (charIndex: int) ((l, c): int*int) =
        if uibeamIndex < List.length uibeamList then
            let uibeam = uibeamList.[uibeamIndex]
            if charIndex < List.length uibeam then
                let (ul, uc) = uibeam.[charIndex]
                if l = ul && c = uc then
                    true
                else
                    // 一致しなかったら次の文字へ
                    let nextCharIndex = charIndex + 1
                    isUiBeam uibeamList uibeamIndex nextCharIndex (l,c) 
            else
                // 次のういビームへ
                let nextUiBeamIndex = uibeamIndex + 1
                isUiBeam uibeamList nextUiBeamIndex 0 (l,c)
        else
            false 
    
    let generate (filePath: string) (finderResult: FinderResult) =
        let mutable content = "# ういビーム検出器探索結果レポート" + Environment.NewLine
        content <- content + Environment.NewLine

        let arr = finderResult.TextCharacterMatrix
        let uibeamList = finderResult.UiBeamsList
        let uibeamCount = uibeamList |> List.length
        if uibeamCount > 0 then
            content <- content + sprintf "検出されたういビームの数 **%d** 件" uibeamCount
            content <- content + Environment.NewLine
            content <- content + "## 探索結果" + Environment.NewLine
            content <- content + Environment.NewLine
            content <- content + "ういビームに相当する部分が太字になっています。" + Environment.NewLine
            content <- content + Environment.NewLine
            let mutable lineIndex = 0
            for line in arr do
                let mutable charIndex = 0
                for c in line do
                    let isUiBeamResult = isUiBeam uibeamList 0 0 (lineIndex, charIndex)
                    if isUiBeamResult then
                        content <- content + sprintf "**%c**" c
                    else
                        content <- content + sprintf "%c" c
                    charIndex <- charIndex + 1

                content <- content + "<br>" + Environment.NewLine
                lineIndex <- lineIndex + 1
        else
           content <- content + "ういビーム検出器はういビームを発見できませんでした。"

        File.WriteAllText(filePath, content, Encoding.UTF8)
