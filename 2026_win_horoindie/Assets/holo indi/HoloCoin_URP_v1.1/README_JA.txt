v1.1 更新時は既存の HoloCoin フォルダー内の同名ファイルを上書きしてください。自作の変更は先にバックアップしてください。別フォルダーに旧版と新版を同時に置くと C# が重複します。既存の .meta や Generated は消さずに残してください。
Assets 内の階層は自由です。画像とシェーダーは各1個だけ配置してください。出力先はシェーダーと同じ階層に作られる Generated または Generated 1 等です。失敗した場合は Console の [HoloCoin 1.1] をクリックし、下の詳細欄を確認してください。

Holo Coin ｜ Unity 6 URP / Maya
1. ZIPを展開し、Assets 内の HoloCoin フォルダーをプロジェクトの Assets 直下にコピー。既存の同名フォルダーとの混在に注意。
2. コンパイル後、Tools > Holo Coin > Create Prefab。Assets/HoloCoin/Generated 内にメッシュ、マテリアル、Prefab を作成。再実行時は別フォルダーに出力。
3. HoloCoin.prefab をシーンへドラッグ。正面はローカル -Z、上は +Y。カメラが Z=-5 から +Z を向く場合はコインを (0,0,0) に置く。親の Scale で大きさを調整。外輪直径1、厚さ0.055。発光の余白を含めると直径1.2。
4. カメラの Post Processing と HDR、URP Asset の HDR を有効にして Global Volume のプロファイルに Bloom を追加。Threshold 1、Intensity 0.35、Scatter 0.6 から試す。各項目のチェックを入れる。既存の Volume があればそちらを使う。Bloom は画面全体に影響する。
5. Play で浮遊と左右の揺れを確認。Visual の Holo Coin Motion で Lift は浮遊幅、Yaw Degrees は揺れ角。連続回転は Yaw Degrees 0、Spin Degrees Per Second 90。Projection.mat で Face brightness は発光倍率、Opacity は濃さ、Scan sweep は移動する光の帯、Glitch distance は横ずれ。元画像内の細い走査線は固定。明るすぎる場合はまず Face brightness を下げる。
6. 親の Sphere Collider は Is Trigger 設定済み。3D物理で取得する場合は大玉側に Rigidbody と Collider を用意し、ゲーム側の OnTriggerEnter 等で得点と消去を実装。取得処理、音、スコアは同梱していない。親は動かさず子だけが浮遊するため、判定は一定。

Maya 用 OBJ（任意。Unity の自動生成には不要）
単位 cm。ファイル > 読み込み で HoloCoin_Maya_cm.obj を開く。画像は Assets/HoloCoin/HoloFace.png。OBJ は形状とUVのみ。Maya上では通常のシェーディング表示で発光しない。正面は +Z。Unity の自動生成メッシュとは軸の扱いが異なる。
自作する場合は 作成 > ポリゴン プリミティブ > 円柱。半径50、高さ5.5、軸の分割数64、高さの分割数1、回転Xを90度。両端の面を削除し側面だけ残す。別の円柱で半径60のキャップを1枚だけ残して中央Z=0に配置。輪の外側10cmは光のにじみ用。音符は画像で表現。
UVエディタで正面はZ軸から平面投影し、中心(U,V)=(0.49,0.51)、半径0.49。側面は縦の辺を1本切って長方形に展開、U=2〜3、V=0〜1 に移動。シェーダーはU>1.5を発光リングとして扱うため0〜1へ再配置しない。メッシュ > 結合。FBX書き出し後にUnityでVisualのMeshを差し替え、Projection.matを適用。正面で音符が反転したら正面のUVだけ左右反転。Unityで外輪直径が1になるよう単位を確認。
