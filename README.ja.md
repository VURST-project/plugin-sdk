# VURST Plugin SDK

<img src="brand/icon.png" width="96" alt="VURST logo">
実験的UPM。サービスごとに独立した周期の型付きパイプラインを持つ。各ステージはPreHook、Action、PostHookを順に実行し、構成時に挿入・削除・無効化・並び替えが可能。失敗時はその呼び出しを止め、ステージと段階を特定する。ドライバーの副作用のロールバックは保証しない。機器の開始は明示的に行う。同一プロセスの提供元は信頼済みコードに限定する。
検証: dotnet run --project Tests~/ContractTests/ContractTests.csproj

## ライセンス
MIT。 [LICENSE.md](LICENSE.md)を参照。

カメラ機能はデバイス選択、変更不可のCPU RGBA8フレーム、回転・ミラー・連番・単調増加タイムスタンプの契約を定義する。

Sensing は明示的なカメラフレームを受け取り、イミュータブルな顔ランドマーク、表情スコア、21点の手ランドマークを返します。未検出も正常な結果であり、デバイス起動や画像保存は行いません。
