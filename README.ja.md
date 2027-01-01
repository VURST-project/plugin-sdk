# VURST Plugin SDK

<img src="brand/icon.png" width="96" alt="VURST logo">
実験的UPM。サービスごとに独立した周期の型付きパイプラインを持つ。各ステージはPreHook、Action、PostHookを順に実行し、構成時に挿入・削除・無効化・並び替えが可能。失敗時はその呼び出しを止め、ステージと段階を特定する。ドライバーの副作用のロールバックは保証しない。機器の開始は明示的に行う。同一プロセスの提供元は信頼済みコードに限定する。
検証: dotnet run --project Tests~/ContractTests/ContractTests.csproj

## ライセンス
MIT。 [LICENSE.md](LICENSE.md)を参照。

カメラ機能はデバイス選択、変更不可のCPU RGBA8フレーム、回転・ミラー・連番・単調増加タイムスタンプの契約を定義する。

Sensing は明示的なカメラフレームを受け取り、イミュータブルな顔ランドマーク、表情スコア、21点の手ランドマークを返します。未検出も正常な結果であり、デバイス起動や画像保存は行いません。

## 任意の顔向き・視線チャンネル

`SensingFrame.HeadRotation` は正面の顔から正立カメラ座標への単位クォータニオン（+X 画像右、+Y 画像上、+Z カメラ側）で、実空間の設置補正は含みません。`LeftEyeGaze` / `RightEyeGaze` は左右の目（人物基準）ごとの相対視線の手掛かりです。正面では X が画像右、Y が上で、値域は [-1, 1] です。絶対視線角や信頼度ではありません。未取得チャンネルは 0 ではなく null、顔未検出時はすべて null です。従来のフレームコンストラクターも利用できます。

## オプションのボディランドマーク

`SensingFrame.Body` は未検出または機能の非対応・無効時に null、`HasBody` は顔・手とは独立した検出状態。 `SensedBody.ImageLandmarks` と `WorldLandmarks` は解剖学的な `BodyLandmark` 順序の不変33点コレクション。画像は正立画像の正規化座標、世界座標は腰中心からの推定メートルで +X は右、+Y は下、+Z はカメラから遠ざかる方向。校正済み絶対位置や実測寸法ではない。各 `SensingBodyPoint` は `Point` と任意の visibility/presence 確率を持つ。未知は null。従来のフレームコンストラクタではボディ結果なし。
