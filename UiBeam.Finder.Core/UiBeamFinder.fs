namespace UiBeam.Finder.Core

// UiBeam.Finder では，文字を座標(タプル型)で管理します．
// 文字列は行列で管理し，(0, 1) は0行2文字目の文字を表します．
module UiBeamFinder =

    // 座標から文字を取得
    let private getChar (charsMatrix: char[][]) (lineIndex: int) (charIndex: int) =
        if lineIndex >= 0 &&  lineIndex < Array.length charsMatrix then
            let line = charsMatrix.[lineIndex]
            if charIndex >= 0 && charIndex < Array.length line then
                Some line.[charIndex]
            else
                None
        else
            None

    let private checkChar (state: int) (c: char) =
        match state with
        | 0 -> CharUtil.isU c
        | 1 -> CharUtil.isI c
        | 2 -> CharUtil.isBi c
        | 3 -> CharUtil.isPrlMark c || CharUtil.isI c
        | 4 -> CharUtil.isMu c
        |_ -> false

    // 再帰的に 'う' に相当する文字のすべての座標を取得して list に格納して返します
    let rec private getUChars (charsMatrix: char[][]) (lineIndex: int) (charIndex: int) (uCharsList: (int*int) list) =
        if lineIndex < Array.length charsMatrix then
            let line = charsMatrix.[lineIndex]
            if charIndex < Array.length line then
                let char = line.[charIndex]
                if CharUtil.isU char then
                    uCharsList @ [(lineIndex, charIndex)] |> getUChars charsMatrix lineIndex (charIndex + 1)
                else
                    uCharsList |> getUChars charsMatrix lineIndex (charIndex + 1)
            else
                // 次の行に移る
                getUChars charsMatrix (lineIndex + 1) 0 uCharsList
        else
            uCharsList

    // state は、いまどの文字を探索しているかを表します
    // 0 -> う、1 -> い、2 -> ビ、3 -> ー、4 -> ム
    // uiBeamList に"ういビーム" の座標セットをリストで格納
    // e.g. [ [ (0,1); (0,2); ... ] ; ... ]
    let rec private findUiBeam (charsMatrix: char[][]) (state: int) (uiBeamList: ((int*int) list) list) =
        // 新しいういビームの座標セットリスト
        let mutable nUiBeamList : ((int*int) list) list = []
        match state with
        | 0 ->
            let ucharsList = getUChars charsMatrix 0 0 []
            for ucharCoordinate in ucharsList do
                nUiBeamList <- nUiBeamList @ [[ucharCoordinate]]

            findUiBeam charsMatrix (state+1) nUiBeamList
        | s when 1 <= s && s <= 4 ->
            for uibeam in uiBeamList do
                let (ll, lc) = uibeam.[state - 1]
                // 次に来る文字の座標セットのリスト
                let nextChars = [| 
                        (ll, lc + 1);  // 横並び
                        (ll + 1, lc);      // 縦読み
                        (ll + 1, lc + 1)   // 斜め読み
                        (ll + 1, lc - 1)   // 斜め読み
                        (ll - 1, lc)       // 上から下への縦読み
                        (ll - 1, lc + 1)   // 上から下への斜め読み
                        (ll - 1, lc - 1)   // 上から下への斜め読み
                        |]
                for (nl, nc) in nextChars do
                    let next = getChar charsMatrix nl nc
                    match next with
                    | Some c -> 
                        // 同じ文字の重複判定を排除する
                        if checkChar state c && uibeam |> List.contains (nl, nc) = false then 
                            let nUiBeam = uibeam @ [(nl, nc)]
                            nUiBeamList <- nUiBeamList @ [nUiBeam]
                        else
                            ()
                    | None -> ()
            findUiBeam charsMatrix (state+1) nUiBeamList
        |_ -> uiBeamList

    /// <summary>
    /// "ういビーム" を探索します
    /// </summary>
    let start (charsMatrix: char[][]) =
        findUiBeam charsMatrix 0 []