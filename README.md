# LibreHardwareMonitor（taketake5656 フォーク版）
[![GitHub license](https://img.shields.io/github/license/LibreHardwareMonitor/LibreHardwareMonitor?label=License)](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/blob/master/LICENSE)

[![NuGet](https://img.shields.io/nuget/v/LibreHardwareMonitorLib?label=NuGet&logo=nuget&logoColor=white)](https://www.nuget.org/packages/LibreHardwareMonitorLib/)
[![NuGet (Prerelases)](https://img.shields.io/nuget/vpre/LibreHardwareMonitorLib?label=NuGet-Prerelease&logo=nuget&logoColor=white)](https://www.nuget.org/packages/LibreHardwareMonitorLib/)
[![Downloads](https://img.shields.io/nuget/dt/LibreHardwareMonitorLib?label=Downloads&logo=nuget&logoColor=white)](https://www.nuget.org/packages/LibreHardwareMonitorLib/)


> **このリポジトリについて**
> 本家 [LibreHardwareMonitor/LibreHardwareMonitor](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor) に、自分用の修正を加えたフォークです。

## このフォークでの変更点
### デスクトップガジェットがスリープ復帰時にクラッシュする問題の修正
「Show Gadget」を有効にしていると、スリープからの復帰時にときどき次の例外で落ちる問題を修正しました。

```
System.InvalidOperationException: Object is currently in use elsewhere.
   at LibreHardwareMonitor.UI.SensorGadget.OnPaint(...)
```

- **原因**：復帰直後にハードウェアが作り直されると、センサーの追加・削除イベントがバックグラウンドの更新スレッドで発生します。このときガジェット（`SensorGadget`）がそのスレッドでサイズ変更と再描画を行い、UI スレッドのタイマー描画と同じ GDI+ の `Graphics` を同時に使っていました。
- **修正内容**：`SensorGadget` で受け取るハードウェア・センサーの追加・削除イベントを、`SynchronizationContext.Post` で UI スレッドに回して処理するようにしました（`LibreHardwareMonitor.Windows.Forms/UI/SensorGadget.cs`）。
- **確認状況**：v0.9.6 ベースの修正版（`fix/gadget-thread-safety` ブランチ）を 2 週間使い、スリープ復帰後のクラッシュが起きないことを確認済みです。

### UI の日本語表示
メニュー・ダイアログ・右クリックメニュー（ツリー／ガジェット／トレイ／グラフ）、ツリーの分類名（電圧・温度など）と列見出しを日本語で表示できます。センサー名（「CPU Total」など）は英語のままです。

- **切り替え方**：Options → Language で「Auto（自動）／English／日本語」を選びます。Auto は Windows の表示言語に従います。切り替えは再起動後に反映されます。
- **翻訳ファイル**：`LibreHardwareMonitor.Windows.Forms/Resources/Languages/Japanese.json`（英語の表示文字列 → 日本語）。訳がない文字列は英語のまま表示されます。
- **Web サーバー**：`data.json` などの出力は英語のままです（Home Assistant などの連携に影響しないようにするため）。

### ビルド済みファイルの入手方法
master に push すると、本家と同じ `master` ワークフローで GitHub Actions のビルドが走ります（NuGet への公開は本家リポジトリでのみ行われます）。

- [Actions](https://github.com/taketake5656/LibreHardwareMonitor/actions/workflows/master.yml) の各実行ページの「Artifacts」からダウンロードできます（保持期間 90 日）。
  - `LibreHardwareMonitor.Windows.Forms`：.NET Framework 4.7.2 版（通常はこちら）
  - `LibreHardwareMonitor.Windows.Forms (.NET 10)`：.NET 10 版

---

以下は本家 README の日本語訳です。

## 概要
Libre Hardware Monitor は、コンピューターの温度センサー、ファン回転数、電圧、負荷、クロック周波数を監視できるフリーソフトウェアです。

## 含まれるもの
| 名前 | ビルド状況 |
| --- | --- |
| **LibreHardwareMonitorLib** <br /> すべての機能を自分のアプリケーションで使えるようにするライブラリ | [![Build status](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions/workflows/master.yml/badge.svg)](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions) |
| **LibreHardwareMonitor.Windows.Forms** <br /> すべてのデータをグラフィカルな画面で表示する Windows Forms アプリケーション | [![Build status](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions/workflows/master.yml/badge.svg)](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions) |
| **LibreHardwareMonitor.Avalonia** <br /> すべてのデータをグラフィカルな画面で表示する Avalonia アプリケーション <br/> _開発中のため、まだおすすめしません_ | [![Build status](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions/workflows/master.yml/badge.svg)](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions) |

## できること
次のようなデバイスから情報を読み取れます。
- マザーボード
- Intel と AMD のプロセッサー
- NVIDIA、AMD、Intel のグラフィックカード
- HDD、SSD、NVMe ドライブ
- ネットワークカード

## ダウンロード
本家の最新リリースは[こちら](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/releases)からダウンロードできます。

### ナイトリービルド
**GitHub** アカウントがあれば、ナイトリービルドを[こちら](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/actions)からダウンロードできます。

アカウントがない場合は、*最新の*ナイトリービルドを
[こちら（Windows.Forms）](https://nightly.link/LibreHardwareMonitor/LibreHardwareMonitor/workflows/master/master/LibreHardwareMonitor.Windows.Forms.zip)
または[こちら（Avalonia）](https://nightly.link/LibreHardwareMonitor/LibreHardwareMonitor/workflows/master/master/LibreHardwareMonitor.Avalonia%20%28win-x64%29.zip)からダウンロードできます。

## 改善に協力するには
LibreHardwareMonitor チームはフィードバックや貢献を歓迎しています。<br/>
お使いのマザーボードで正しく動作するか確認してみてください。メーカーによってデータの読み取り方が少しずつ異なるため、不正確な点に気づいたらプルリクエストを送ってください。提案や改善案があれば、気軽に Issue を作成してください。

### 対応している .NET のバージョン

| ターゲット | ライブラリ | Windows.Forms | Avalonia |
| --- | --- | --- | --- |
| .NET Framework 4.7.2 | ✅ | ✅ | ❌ |
| .NET Framework 4.8.1 | ✅ | ✅ | ❌ |
| .NET Standard 2.0 | ✅ | ✅ | ❌ |
| .NET 10 | ✅ | ✅ | ✅ |
| .NET 11 | ✅ | ❌ | ❌ |

## 開発者向け情報
**自分のアプリケーションにライブラリを組み込む**
1. [LibreHardwareMonitorLib](https://www.nuget.org/packages/LibreHardwareMonitorLib/) NuGet パッケージをアプリケーションに追加します。
2. 下のサンプルコードを使います。

**サンプルコード**
```c#
Computer computer = new Computer
{
    IsCpuEnabled = true,
    IsGpuEnabled = true,
    IsMemoryEnabled = true,
    IsMotherboardEnabled = true,
    IsControllerEnabled = true,
    IsNetworkEnabled = true,
    IsStorageEnabled = true,
    IsPowerMonitorEnabled = true,
};

computer.Open();
computer.Accept(new UpdateVisitor());

foreach (IHardware hardware in computer.Hardware)
{
    Console.WriteLine("Hardware: {0}", hardware.Name);
    
    foreach (IHardware subhardware in hardware.SubHardware)
    {
        Console.WriteLine("\tSubhardware: {0}", subhardware.Name);
        
        foreach (ISensor sensor in subhardware.Sensors)
            Console.WriteLine("\t\tSensor: {0}, value: {1}", sensor.Name, sensor.Value);
    }

    foreach (ISensor sensor in hardware.Sensors)
        Console.WriteLine("\tSensor: {0}, value: {1}", sensor.Name, sensor.Value);
}

computer.Close();

public class UpdateVisitor : IVisitor
{
    public void VisitComputer(IComputer computer) => computer.Traverse(this);

    public void VisitHardware(IHardware hardware)
    {
        hardware.Update();
        foreach (IHardware subHardware in hardware.SubHardware)
            subHardware.Accept(this);
    }

    public void VisitSensor(ISensor sensor) { }

    public void VisitParameter(IParameter parameter) { }
}
```

**管理者権限**

一部のセンサーは、データの取得に管理者権限が必要です。IDE を管理者権限で再起動するか、プロジェクトに [app.manifest](https://learn.microsoft.com/en-us/windows/win32/sbscs/application-manifests) ファイルを追加して requestedExecutionLevel を requireAdministrator に設定してください。

### 使用するカーネルドライバー

- **HAWK**：完全にポータブルな [BlackSharp.Driver](https://github.com/Blacktempel/BlackSharp.Driver) を同梱しており、Windows と Linux で動作します（Linux では DKMS モジュールも利用可能）。
- **PawnIO**：Windows で [PawnIO ドライバー](https://github.com/namazso/PawnIO) とその[モジュール](https://github.com/namazso/PawnIO.Modules)を使ってハードウェアにアクセスします。
  Windows.Forms 版には PawnIO ドライバーのインストーラーが含まれています。

Windows.Forms 版では、**オプション → ハードウェアドライバー**（Options → Hardware Driver）でドライバーを選べます。

ライブラリを使うアプリケーションでは、`Computer.Open()` を呼ぶ前に
`HardwareDriver.Kind` を `HardwareDriverKind.Hawk` または `HardwareDriverKind.PawnIo` に設定します。
どちらの型も `LibreHardwareMonitor.KernelDriver` 名前空間にあります。

選択するドライバーを変更したり `HardwareDriver.Close()` を呼んだりする前に、開いている Computer セッションをすべて閉じてください。

## 注意

> [!WARNING]
> `librehardwaremonitor.com` とは**無関係**です。<br>
> 安全のため、このサイトは利用しないでください。

## 謝辞

以下のすべての貢献者と、ツールを提供してくれた JetBrains に感謝します。

<a href="https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/graphs/contributors">
  <img src="https://contrib.rocks/image?repo=LibreHardwareMonitor/LibreHardwareMonitor" />
</a>

## ライセンス
LibreHardwareMonitor は MPL 2.0 でライセンスされた、自由でオープンソースのソフトウェアです。一部は別の条件でライセンスされています。[THIRD-PARTY-LICENSES](https://github.com/LibreHardwareMonitor/LibreHardwareMonitor/blob/master/THIRD-PARTY-NOTICES.txt) を参照してください。
