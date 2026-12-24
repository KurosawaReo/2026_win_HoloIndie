Neon Route ｜ Unity 6 URP 用・回転ステージの路面

1. 展開した Assets 内の NeonRoute フォルダーをプロジェクトの Assets にコピー。README とプレビュー画像は不要です。
2. Project で Create > Material。Shader を HoloStage > NeonRoute に変更します。
3. Hierarchy で回転するメッシュ本体を選択します。Mesh Renderer > Materials の該当スロットに作成したマテリアルを割り当てます。モデル全体に使うと左右の丸い部分も濃紺に変わります。左右を残す場合は、Mayaで中央の面に専用マテリアルを割り当て、Unityでもそのスロットだけ差し替えてください。
4. Mesh Filter と Mesh Renderer がある同じ物体に NeonRouteFit.cs をドラッグ。親の空オブジェクトには付けません。自動でメッシュ中心と半径を取得します。静的バッチングの対象から外します。メッシュ差し替え後はコンポーネントのメニューから Fit To Mesh。
5. マテリアルの Show Alignment をオン。水色の帯が道、白線が中央、ピンクが縁です。Axis or UV は円筒の回転軸。画像からは LocalX を想定。横向きに帯が出るなら LocalY または LocalZ。FBX取り込み後のメッシュ自身の座標で判断します。
6. Road Width / Mesh Width は道幅÷メッシュ全幅。両側を含む一体モデルは 0.34 を起点に調整。別スロットでもMesh Filterが全体なら同じ設定。中央の円筒だけ独立したメッシュなら 1。Road Center Shift で横ずれを補正し、Show Alignment をオフにします。
7. 実際にモデルを回す場合は Surface Turns Per Second を0のままにします。固定メッシュで模様だけ流す場合は 0.03。逆方向は -0.03。Light Speed は中央のラインの明るい部分だけを動かします。コインや障害物の位置・判定には影響しません。

UVモード
一周が0～1でつながり、走行面が長方形のUVなら、幅がU方向の場合UVWidthU、幅がV方向の場合UVWidthV。UVモードはFit不要。中央帯のUVだけで0～1を使う場合は幅1。複数のUV島や伸びがある場合はLocal方式推奨。モデルの軸が傾いている場合はMaya側で軸を合わせるかUV方式を使用します。
スクリプトを使わない場合は Manual Center XYZ にメッシュのローカル中心、Manual Half Size XYZ に各軸の寸法の半分を入力します。Fit が有効な場合はこれらの値が上書きされます。

見た目
・等高線の密度は Contour Density、明るさは Contour Glow。Route Glow / Meter Glow / Edge Glow を0にすると各発光を消せます。
・Circumference / Road Width は路面円周÷道幅。ルート上の点が縦長なら増やし、横長なら減らします。
・路肩のバーは時間で動く演出で、実際の音源解析やAudioLinkは含みません。Meter Speedを0で停止。ガードレールは立体生成しません。
・既存のピンクアローやコインは別のオブジェクトのまま使用します。重なる場合は路面から少し浮かせます。
・HDRとBloomを使うと輪郭に光がにじみます。既存のBloom設定で各Glowを先に調整。Glowは周囲を照らすライトではありません。
・不透明Unlit。向きに応じた簡易光沢です。リアルタイム反射、影の受け取り、投影は含みません。暗い背景に合わせた設計です。
・添付のプレビューは描画式をGLSLに移して簡易投影したものです。Unity、実際のFBX、Bloomでの検証は未実施です。
