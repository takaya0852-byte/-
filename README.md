# Reverse Run — 逆操作ラン

スワイプの **逆方向に進む** 中毒性のあるミニマルランゲーム。
本リポジトリには以下の **2つの実装** が入っています。

| 実装 | 目的 | 動かし方 |
|---|---|---|
| **Unity (C#)** `Assets/Scripts/` | 本番実装 (iOS / Android) | Unity 2022 LTS 以降で開く |
| **Web (HTML/JS)** `index.html` | **今すぐテストプレイできる** 軽量プロトタイプ | ブラウザで開くだけ |

---

## 1. まずテストプレイしたい人へ (Web版)

### ローカルで開く

```bash
# リポジトリ直下で
python3 -m http.server 8000
# ブラウザで http://localhost:8000 を開く
```

あるいは `index.html` をブラウザで直接ドラッグ＆ドロップしても動きます。

### スマホで試す

同じ Wi-Fi にいる PC で `http.server` を起動し、
スマホから `http://<PCのIP>:8000` を開くだけ。

### 操作

- **スワイプ**: 4方向 (上下左右)。**入力の逆方向** に進む。
- **キーボード (PCのみ)**: 矢印キーがスワイプ相当 / Enter / Space で開始。
- 壁に当たったら **GAME OVER**。RETRY ボタンでやり直し。REVIVE (AD) はリワード広告復活の仮実装。

### モード切替 (スコア連動)

| スコア | モード |
|---|---|
| 0〜9 | NORMAL (そのまま) |
| 10〜19 | REVERSE_X (左右反転) |
| 20〜29 | REVERSE_Y (上下反転) |
| 30〜39 | REVERSE_ALL (全反転) |
| 40〜 | RANDOM (毎スワイプでランダム) |

切替時は **0.3 秒停止** し、画面中央に "MODE: XXX" が表示されます。

---

## 2. Unity 実装 (本番)

### 2.1 クラス設計 (責務)

```
GameManager  … 状態遷移 / スコア / フェーズ切替 / 難易度適用。全体のオーケストレータ。
PlayerController … 一定速度で最後に指示された方向へ進む。Rigidbody2D kinematic。
CollisionHandler … Player に付与。Wall レイヤー接触で死亡イベントを発行。
InputManager … スワイプ検出 → モード変換 → 0.25秒遅延(FIFO) → OnMoveCommand 発行。
  └ SwipeDetector … 純粋なスワイプ検出 (Unity Input への依存をここに閉じ込め)。
StageGenerator … プレイヤー前方に通路セグメントを連続生成し、後方は回収 (プーリング)。
  └ CorridorSegment … 左右壁の配置だけを担当する軽量 MonoBehaviour。
UIManager … Start / Play / Result パネル切替、スコア/Best/フェーズ表示、PlayerPrefs保存。
AudioManager … GameEvents.OnPlaySfx(id) を購読してSEを鳴らす + 振動。
AdManager … インタースティシャル/リワード広告の仮実装 (IAdProvider で差し替え可能)。
GameConfig (ScriptableObject) … 全パラメータを一元管理。企画側が数値を調整するだけで完結。
GameEvents (static) … 全イベントを集約する疎結合バス。依存方向はこの一方向にだけ流れる。
```

依存方向は `GameEvents` を中心とした pub/sub のみ。
各マネージャは互いを直接参照しない (GameManager だけが参照を持つ)。

### 2.2 シーン構成 (Hierarchy)

```
GameScene
├─ Managers
│   ├─ GameManager          (GameManager.cs, GameConfig assigned)
│   ├─ InputManager         (InputManager.cs)
│   ├─ UIManager            (UIManager.cs)
│   ├─ AudioManager         (AudioManager.cs + AudioSource)
│   └─ AdManager            (AdManager.cs)
├─ Player                   (Rigidbody2D kinematic, CircleCollider2D, SpriteRenderer 白丸)
│   └─ PlayerController.cs + CollisionHandler.cs
├─ Stage
│   ├─ StageRoot            (Empty — 生成された通路が入る親)
│   └─ StageGenerator       (StageGenerator.cs, segmentPrefab / player / segmentRoot 参照)
├─ Camera
│   └─ Main Camera          (Orthographic, プレイヤー追従スクリプトを付ける)
└─ UI (Canvas / Screen Space - Overlay)
    ├─ StartPanel           (Title, "TAP TO START", BEST score)
    ├─ PlayPanel            (Top: Score, 中央: PhaseBannerCanvas)
    └─ ResultPanel          (SCORE / BEST / RetryBtn / ReviveBtn)
```

### 2.3 Prefab: `CorridorSegment`

```
CorridorSegment (CorridorSegment.cs)
├─ LeftWall   (SpriteRenderer gray, BoxCollider2D, Layer: Wall)
└─ RightWall  (SpriteRenderer gray, BoxCollider2D, Layer: Wall)
```

`CorridorSegment.Configure()` が幅・位置をランタイムで設定します。

### 2.4 初心者向けセットアップ手順

1. **新規 Unity プロジェクト作成** (2D, URP任意)。`Assets/Scripts/` を本リポジトリからコピーする。
2. **TextMeshPro を Import** (Window > TextMeshPro > Import TMP Essential Resources)。
3. **レイヤー追加**: Edit > Project Settings > Tags and Layers で `Wall` レイヤーを追加。
4. **GameConfig 作成**: Project ビューで右クリック → `Create > ReverseRun > GameConfig` を作成。
5. **Prefab 作成**:
   - `CorridorSegment` プレハブ: 空 GameObject 下に `LeftWall` / `RightWall` (白か灰色の Square Sprite) を配置。両方に `BoxCollider2D` を付与、`Layer = Wall`。ルートに `CorridorSegment.cs` をアタッチし、`leftWall` / `rightWall` を参照にドラッグ。
6. **シーン配置**:
   - `Player` GameObject: 白い丸 Sprite + `Rigidbody2D (Kinematic)` + `CircleCollider2D` + `PlayerController.cs` + `CollisionHandler.cs` (wallLayer に `Wall` を選択)。
   - `GameManager` など各 Manager 空 GameObject を置いて対応スクリプトをアタッチ。
   - `StageGenerator` の Inspector で `segmentPrefab` / `player` / `segmentRoot` / `config` を参照。
   - `GameManager` の Inspector で `config` / `player` / `inputManager` / `uiManager` / `adManager` を参照。
7. **UI 作成**: Canvas に Start / Play / Result の3パネルを作り、`UIManager` の各 SerializeField にドラッグ。
8. **Player Settings**: Resolution = Portrait 固定、Target FPS = 60 (GameManager.Awake 内で設定済み)。
9. **Play** → TAP TO START で遊べます。

### 2.5 拡張ポイント

- **スキン**: `PlayerController` の SpriteRenderer を差し替えるだけ。`SkinConfig (ScriptableObject)` を作れば切替 UI も簡単に足せる。
- **ランキング**: `UIManager.HandleScore` で `GameCenter / Google Play Games` のスコア送信 API を呼ぶ。
- **新モード追加**: `InputMode` に enum 値を足し、`InputManager.Transform` に case を追加。`GameConfig.phases` に1行足せば出現。
- **広告 SDK 差し替え**: `IAdProvider` を実装したクラス (AdMob / UnityAds) を用意し、`AdManager.Awake` で差し替え。

### 2.6 モバイル最適化のポイント

- `Application.targetFrameRate = 60` / `vSyncCount = 0`。
- スポーンはオブジェクトプール (`Queue`/`Stack`) で GC 0 を狙う。
- `Update` は必要なものだけ (InputManager / StageGenerator / GameManager)。
- 入力は `UnityEngine.Input` の軽量 API のみ。
- `Rigidbody2D` は Kinematic。物理演算なし。
- UI テキストは TMP。更新はスコア変化時のみ。
- 音: `PlayOneShot` 単発、AudioSource 1つだけ。

---

## 3. ディレクトリ

```
.
├─ index.html                           ← Web プロトタイプ (テストプレイ用)
├─ needle.svg                           ← (未使用アセット)
├─ README.md
└─ Assets/
   └─ Scripts/
      ├─ Config/GameConfig.cs           ← ScriptableObject (全パラメータ)
      ├─ Core/
      │   ├─ GameState.cs               ← enum
      │   ├─ InputMode.cs               ← enum
      │   ├─ GameEvents.cs              ← static event bus
      │   └─ GameManager.cs             ← 状態/スコア/フェーズ
      ├─ Player/
      │   ├─ PlayerController.cs
      │   └─ CollisionHandler.cs
      ├─ Input/
      │   ├─ SwipeDetector.cs           ← 純粋ロジック
      │   └─ InputManager.cs            ← 遅延キュー + モード変換
      ├─ Stage/
      │   ├─ CorridorSegment.cs
      │   └─ StageGenerator.cs          ← 無限生成 + プール
      ├─ UI/UIManager.cs
      ├─ Audio/AudioManager.cs
      └─ Ads/AdManager.cs               ← IAdProvider + Dummy
```

---

## 4. 仕様サマリ

- 画面: 縦固定 / 60FPS / 背景 `#111`
- プレイヤー: 白円 / 一定速度 (5→9 u/s) / 加速度なし
- 入力: スワイプ (最小 40px) / **0.25〜0.40 秒の FIFO 遅延**
- ステージ: 通路型 / 幅 3.0 → 1.2 / セグメント長 3〜6
- スコア: 進行距離 / 3
- フェーズ: スコア 10/20/30/40 で NORMAL → REVERSE_X → Y → ALL → RANDOM
- ゲームオーバー: 壁接触
- 広告: 3 プレイごとインタースティシャル / リワードで復活

---

Happy reverse running. 🙃
