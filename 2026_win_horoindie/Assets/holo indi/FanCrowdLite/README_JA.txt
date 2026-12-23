FanCrowd Lite / Unity 6 URP
1. FanCrowdLite フォルダーを Assets 直下にコピー。旧版も残せます。
2. 通常のシーンで再生を止め、Tools > Fan Crowd > Create Lite Prefab を1回実行。
3. 原点に出現。選択したままシーンビューで F。手前の顔はローカル -Z 向き。
4. Assets/FanCrowdLiteGenerated に保存された FanCrowdLite.prefab を複製して利用。
   再実行すると別フォルダーが作られます。Ctrl+Z で取り消せるのはシーンへの配置のみです。
5. 旧版を配置済みなら同じ親の下で旧版の Transform をコピーし、新版へ「コンポーネントの値を貼り付け」。旧版を無効化して動作確認。
   タグ、レイヤー、衝突処理、外部参照は必要に応じて再設定。生成する Box Collider は通常の物理衝突用です。
6. 再生すると8本が動きます。親の Fan Crowd Lite Wave で Degrees（振り幅）、Bpm（1拍で片道）を調整。
   Pink、Mint、Lilac、Gold の各マテリアルの BPM は明滅用。振りと同じテンポにするには両方を同じ値にします。
   Rainbow Cycles Per Second は 0 で固定色、0.2 で5秒周期。Glow は3から調整。
   発光のにじみにはカメラのポストプロセスとHDR、Volume の Bloom を使用。周囲への照明効果はありません。
   Crowd.mat の Head、Body、Eyes で全体の色を変更。陰影は固定方向で、リアルタイム影は使用しません。
7. 本体は各パーツを結合した単一メッシュ。ペンライトは8本が同じメッシュを共有。動く部分は Static にしないでください。
   配置後はシーンを保存。生成したアセットとスクリプト、シェーダーは残してください。
