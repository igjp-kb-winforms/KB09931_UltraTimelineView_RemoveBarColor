# UltraTimelineView 予定の枠の上に表示されている太い線を消したい場合

UltraTimelineView に予定を表示したときに、予定の枠の上に表示される太い青い線を消すサンプルです。
この線は、予定を表す `Appointment` オブジェクトの `BarColor` プロパティで色を指定できます。
このサンプルでは、`BarColor` に `Color.Transparent` を指定して、線を消しています。

詳しい解説は、KB 記事「[UltraTimelineView – 予定の枠の上に表示されている太い線を消したい場合](https://kb.jp.infragistics.com/?p=9931)」を参照してください。

## ポイント

- [Form1.cs](KB9931_WinFormsApp1/Form1.cs): 0 番目の `Appointment` の `BarColor` に `Color.Transparent` を指定しています。

## 実行方法

Visual Studio でソリューション `KB9931_WinFormsApp1.sln` を開いて実行してください。
ターゲットフレームワークは net6.0-windows で、NuGet パッケージ `Infragistics.WinForms.Schedule` 22.2.16 を使います。パッケージの復元には、Infragistics の NuGet フィードが必要です。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
