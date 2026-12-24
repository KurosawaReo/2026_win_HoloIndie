Pink Arrow ｜ Unity 6 ・ URP 17.6 向け

1. ZIP を展開し、Assets 内の PinkArrow フォルダーをプロジェクトの Assets にコピー。
2. Hierarchy で、4本だけをまとめた親を1個選択。結合済みなら矢印のオブジェクト1個を選択。床やほかの物を含めないこと。Static の Batching Static はオフ。
3. Tools > Pink Arrow > Apply to Selected を1回実行。配下の MeshRenderer（非アクティブを含む）のマテリアルを差し替え、影を無効化します。元のマテリアルファイルは変更しません。変更は Ctrl+Z で戻せます。作成した .mat は残ります。
4. Play で確認。選択した親の Pink Arrow Flow で Axis を矢印の列に沿うローカル軸に合わせます。Auto は親座標で最も長い方向。向きが逆なら Reverse をオン。初期状態は負から正へ進みます。
5. Steps は別々の4本なら4。各Renderer中心を軸で並べ、1本ずつ点灯します。結合済みは既定0で面に沿って連続的に流れます。結合済みでも4にすると等間隔の4区間に分けて点灯します。形状が区間をまたぐ場合は0がおすすめ。
6. Assets/PinkArrowGlow.mat を開き Loop Seconds で一周の秒数（初期1.2）、Idle Glow で待機時、Peak Glow でピークの明るさ、Pulse Width で幅、Pause Fraction で休止割合を調整。Scan Lines と Scan Strength は走査線。Phase Offset で別の列とのタイミングを調整。適用を繰り返すと新しい .mat が生成されます。
7. 光をにじませる場合は URP の HDR とカメラの Post Processing を有効にし、Global Volume の Bloom を設定。Threshold 1、Intensity 0.3 から試します。床面と重なる時は矢印を表面から少し離します。発光は自己発光で、周囲に実際の照明を投射しません。

UV・テクスチャ不要。選択した親ごと移動・回転するステージで使用可能。子の位置や形状を個別に変えた場合はコンポーネントのメニューで Refresh Flow を実行してください。実行中の連続した子の並べ替えには未対応。1 Renderer あたり単一素材の矢印を使用します。床と一体のメッシュは先に分離してください。描画にはシェーダー時間を使うのでゲームの timeScale が0の間は停止します。
プレビューは同じ発光タイミングを使った参考動画です。モデルとシーンは含みません。
