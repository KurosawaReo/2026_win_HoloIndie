Neon Side EQ ｜ Unity 6 URP 17.6 向け

路面の変更
・既存の HoloStage/NeonRoute マテリアルで Meter Glow を0にします。路面の等高線とGPSは残ります。路肩の細線も消したければ Edge Glow を0にします。旧Shaderの上書きはありません。

左右の板の設定
1. ZIPの Assets/NeonSideEQ をUnityのAssets内へコピーします。Toolsメニューは使いません。
2. Project で Create > Material を選び、名前を MAT_SideEQ にします。Shader を HoloStage > SideEqualizer に変更。
3. 左右の板それぞれの Mesh Renderer > Materials > Element 0 に同じマテリアルを設定します。各板は中心の同じ一周分の輪で、単独の MeshRenderer を想定します。板に厚みがある場合、表裏が二重発光するので、面を1枚にして使うのがおすすめです。Cast Shadows は Off、Batching Static はオフ推奨。
4. 板の共通の親に NeonSideEQ.cs を1個追加。Panels の Size を 2 に設定し、Hierarchy の左板と右板の MeshRenderer を1つずつ登録します。空なら配下を自動検索します。親がない場合は空オブジェクトを作って2枚を手動登録できます。実行中に差し替えた場合はコンポーネントのメニューで Refresh Panels。
5. Show Alignment をオン。板の内周が水色、外周がピンク、上下の境界が白なら正しく投影されています。確認後オフ。
6. Ring Axis はリングの面に垂直なローカル軸。左右方向がXなら LocalX。左右のFBXのローカル軸が違うときはマテリアルを複製し、片側だけ変更します。
7. Inner Radius Ratio は内半径÷外半径。初期値0.87。路面に根元が隠れるなら増やし、板の下部に空白ができるなら減らします。外縁は Outer Radius Ratio 1。リング全体が円盤で路面に埋まる場合、内半径には路面の半径を使用。値は必ず Inner < Outer。
8. UVが長方形でUが一周、Vが高さなら、Ring Axis を UV、Inner を0、Outer を1にできます。上下逆なら Reverse Height。部分的な弧・セクション分割モデルではUV方式を推奨します。通常のローカル方式ならUV不要です。

アニメーション
・Music が空、または編集時は疑似アニメーション。Demo Speedで速度調整。音は生成しません。
・Music に再生用のAudioSourceコンポーネントを登録し、Play中にその音源が再生されると、チャンネル0を16帯域に分けて左右共通で表示します。未再生・一時停止中は最低位置に下がります。AudioClipの直接登録はできません。
・Gain は感度。反応が弱ければ38→80、上まで張り付けば38→12。Attackは立ち上がり、Releaseは戻りの秒数。LED Rows を0にすると連続したバーになります。Bar Glow と Rail Glow は周囲への照明ではなく自己発光です。
・バーの間隔は Bars Per Ring で調整。16帯域を往復して並べるので32の倍数を推奨します。初期値288。Glass Opacityを0にすると背景が抜けます。
・音声の解析を使う場合、ビルド対象の GetSpectrumData 対応を確認してください。PC用Unityを想定しています。
・Unityと実モデルでは未検証です。プレビューは疑似アニメーションの式をGLSLに移して簡易的な光のにじみを加えたものです。
