# HoloCoin V2 — Model & Unity Kit

ピンクと白の発光を使ったホログラムコイン。Unity 6 / URP 17.6 向け。
AI生成画像・画像テクスチャ・外部パッケージは使用しません。
MeshPreview.png は実際のメッシュを投影した形状確認用プレビューで、ゲーム素材ではありません。UnityのBloom・走査線の描画結果ではありません。

## 最短導入（Unityだけで作成）

1. ZIPを展開し、中の Assets/HoloCoinV2 フォルダをUnityプロジェクトの Assets 直下にコピーします。V1とは異なる名前空間・Shader名・メニューです。V1の削除は不要です。
2. Unityの Project Settings > Graphics と Quality を確認し、実際に使用するRender Pipeline AssetをURPに設定します。
3. コンパイルが終了したら、Tools > Holo Coin V2 > Create Prefab を実行します。
4. HoloCoinV2/Generated 内の HoloCoinV2.prefab をシーンへドラッグします。再生成すれば別の Generated フォルダが作られるため、既存の調整済み素材は残ります。
5. 親を移動・回転・拡大縮小します（XY平面、厚みZ、直径0.5m）。カメラを (0,0,-3)、回転(0,0,0) に置けば正面から確認できます。好みのサイズに親Scaleを調整してください。裏側では立体の音符が左右反転して見えるため、初期設定は連続回転をせず揺れます。
6. GameビューでPlay。下記Bloom設定で光を確認します。

生成されるPrefabの構造

- HoloCoinV2（SphereCollider / HoloCoinV2Pickup）
  - Visual（HoloCoinV2Motion）
    - PinkRing（外周8分割・内側の細いピンクリング）
    - WhiteNote（連桁付き音符、白い弧4つ、短い目盛8つ）
    - GlassDisc（中央の透明面）

別Prefab HoloCoinV2_Burst には、取得時の拡大リングと8個の光の破片が含まれます。

## Bloomの設定（Unity 6 URP）

1. 使用中のURP AssetでHDRを有効にします。カメラでもHDRを有効またはパイプライン設定に従う状態にします。
2. カメラのRendering設定でPost Processingにチェックを入れます。
3. Hierarchyで右クリック > Volume > Global Volume。既存のGlobal Volumeがあれば利用します。
4. Profileを作成（New）。Add Override > Post-processing > Bloom。
5. Threshold 1 / Intensity 0.35 / Scatter 0.6 を初期値にします。各パラメータのOverrideをONにしてください。プロジェクト全体の露出・トーンマッピング次第で調整が必要です。
6. Bloomなしでも色と透明・スキャンラインは表示されます。Bloomで発光が強すぎる場合はまずマテリアルのEmissionを調整します。

## Shaderの調整

GeneratedにあるPink、White、Glassの各マテリアルを選択してください。

| 項目 | 用途 |
|---|---|
| Glow Color | HDR発光色 |
| Emission | 発光倍率。初期値 Pink 2.5 / White 2.1 / Glass 1.0 |
| Opacity | 不透明度。初期値 Pink/White 1、Glass 0.14 |
| Scan Lines Across 50cm | 直径50cmあたりの走査線密度。初期値40 |
| Scan Strength | 走査線の濃さ。初期値 Pink .22 / White .13 / Glass .75 |
| Scan Speed | 走査線の移動速度（周期/秒） |
| Sweep Strength / Speed | 大きく移動する光の帯 |
| Glitch Amount | 行単位の明滅。標準は0、0.15～0.4程度で追加 |
| Fade | 透明化（取得エフェクトで制御） |
| Cull / Depth Write | 面の描画と深度。初期設定を推奨 |

すべて頂点座標から生成しています。UV・画像は不要です。走査線の密度はメッシュのローカル座標Yに依存し、遠景では微細な縞を弱めています。透明面はDepth Write OFF、発光枠/音符はDepth Write ON、描画順は3000→3010→3020（取得FX）。複数の透明コインが重なると透明物の描画順による見え方の差が出る場合があります。

## 浮遊・回転

VisualのHoloCoinV2Motionで設定。
- Amplitude 0.035（m）: 上下の振幅。親の拡大率に比例。
- Frequency 0.8（Hz）: 上下の周波数。
- Yaw Swing 18（度）: 左右の揺れ幅。
- Spin Degrees Per Second 0: 連続回転したい場合は90程度に変更し、Yaw Swingを0にします。
- Random Phase: 複数コインが同時に同じ動きをしないよう個体差を付けます。
親は動きません。コライダーは固定され、子の表示だけ動きます。

## 大玉で取得する

1. 大玉に3D ColliderとRigidbodyを設定します（すでにあるなら再追加不要）。コイン側にはSphereColliderのIs Triggerが設定済みです。物理レイヤーの衝突マトリクスで両者の組み合わせが許可されていることを確認。
2. 大玉のColliderまたはRigidbodyのGameObject（またはルート）のTagをPlayerにします。既存のタグを使う場合、コインのCollector Tagをそのタグ名に変更します。
3. Collector Layersを大玉のColliderが所属するレイヤーに絞ります。空のCollector Tagはレイヤー条件のみで判定するため、必要な場合だけ使用します。
4. 取得で一度だけ判定が有効になり、リングと光の破片の消滅演出を生成し、On Collected(int) を呼び、コイン本体をDestroyします。
5. InspectorでOn Collectedをスコア管理の public void AddScore(int amount) に接続します。Score Value（既定1）が渡されます。ゲームマネージャーやスコアシステム自体は既存ゲームに合わせて接続します。

例（既存管理スクリプトのメソッド）
```csharp
public void AddScore(int amount)
{
    score += amount;
    // ここで既存のUIを更新
}
```

物理を使用せず既存の距離判定システムで取得させる場合は、対象のHoloCoinV2Pickup.Collect()を呼べます。
効果音は同梱していません。必要な場合は既存の取得イベントに接続してください。
取得FXは0.42秒で消去されます。大量同時取得を行うゲームではプーリングへの変更を検討してください。

## Maya（日本語UI）

方法A / Pythonによる自動モデリング

1. Mayaの「ウィンドウ > 一般エディタ > スクリプト エディタ」を開きます。
2. Pythonタブで「ファイル > スクリプトを開く」から Maya/HoloCoinV2_Model.py を開き、全体を実行します。または以下を実行（パスは実際の展開先に置換）。

```python
import runpy
runpy.run_path(r"C:/your/path/Maya/HoloCoinV2_Model.py", run_name="__main__")
```

3. HoloCoinV2 グループが生成されます。実寸50cm、厚み2cmです。Maya側ではsurfaceShaderでピンク・白・透過を確認できます。Unityのリアルタイムの走査線やBloomはMaya用モデルには含まれません。
4. 生成したオブジェクトは通常のMayaメッシュとして頂点・エッジ・面を編集できます。

方法B / OBJ（Python不要）

「ファイル > 読み込み」で Maya/HoloCoinV2_cm.obj を選択。隣にMTLを置いてください。OBJはcm前提の座標なので、Mayaのシーン単位と読み込み時のスケールを確認してください。

Mayaで編集したモデルをUnityへ持ち込む場合

- 3つのパーツの中心を同じ位置、正面XY・厚みZとして維持し、トランスフォームをフリーズ（必要な場合）。
- HoloCoinV2グループを選択し「ファイル > 選択項目の書き出し」でFBXエクスポート。FBXプラグインが未ロードならプラグイン マネージャで fbxmaya を読み込みます。
- UnityにFBXをインポートし、直径が0.5mになることと向きを確認。
- 作成済みPrefabを複製し、Visualの3つのMeshFilterにFBXの各Meshを設定するか、編集済みFBXの子階層をVisualの下に配置して各RendererへPink / White / GlassのMaterialを設定します。後者では元の表示用3パーツを削除してください。
- 走査線は各メッシュ固有の座標を使うため、原点とサイズを保持することを推奨します。大きく形状変更した場合はShaderのScan Density等を調整します。

## 構造・負荷

| パーツ | 頂点数 | 三角形数 |
|---|---:|---:|
| PinkRing | 354 | 544 |
| WhiteNote | 182 | 232 |
| GlassDisc | 65 | 64 |
| 合計 | 601 | 840 |

原寸直径50cm、厚み2cm。コイン本体3メッシュ・3共有マテリアル。通常は3Renderer/コイン。動かない親のSphereCollider、独立した表示子。ShaderはURP用のUnlit、テクスチャ読み込みなし、単一Passです。多数のコインでは透明オーバードローとBloomの負荷も確認してください。SRP Batcher向けUnityPerMaterial構造を使用していますが、実際のDraw Call/フレームレートは端末で計測してください。

## エラーが出た場合

- V1では画像とShaderのエラーが同一表示でしたが、V2ではそれぞれのファイル名・パス・Shaderエラーの詳細をConsoleに出します。
- Assets内にHoloCoinGeometry.jsonとHoloProjectionV2.shaderが各1つ必要。ZIP内のフォルダを丸ごとコピーします。V2を別々の場所に重複コピーしないでください。
- Shaderがピンク表示の場合、GraphicsとQualityのURP Asset設定およびConsoleのShader errorを確認。
- コンパイルエラーが他スクリプトにあってもEditorメニューが表示されない場合があります。
- 取得しない場合、Playerタグ、Colliderレイヤー、Rigidbody、Is Trigger、衝突マトリクスを確認。On Collectedイベントは別途接続が必要です。
- 透明面や光の輪が見づらい場合はGlass Opacity、Emission、Bloom、カメラの向きを確認してください。

## 検証状況

Maya/Unity実行環境はこの作成環境にありません。Unity 6 URP 17.6 とMayaを対象にコードを用意しましたが、各アプリでの実コンパイル、Play Mode、見た目の最終確認は未実施です。Tests/validate_geometry.pyで生成データ一致、頂点座標・三角形の縮退、インデックス範囲、外周と音符の閉じた面の接続、最大半径・厚み、1000三角形未満を検証しました。Testsにはジオメトリ検証だけが含まれます。

公式参考（URP Shader構成）
https://docs.unity3d.com/ja/current/Manual/urp/urp-shaders/birp-urp-custom-shader-upgrade-guide.html
