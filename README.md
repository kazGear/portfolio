# KazApp — Portfolio

複数のWebサービスと、それを支えるデータ収集・監視・運用機能を統合した個人開発、学習目的のプロジェクトです。

IT案件やギターのデータ収集から、DBへの蓄積、検索・分析API、UIの実装までを一貫して構築しています。
Docker Composeによる環境構築やVPSへのデプロイ、定期バッチ、システム監視も開発対象としています。

[本番サイトを開く](https://kazapp-trial.com/)

## 主な機能

| サービス | 概要 |
| --- | --- |
| IT案件検索・分析 | 複数の案件サイトから収集したIT案件の検索と市場傾向の可視化 |
| Guitar Gallery | メーカー公式サイトから収集したギターの検索・スペック閲覧 |
| Guitar Data API | ギター情報と検索用マスタを提供する公開REST API |
| Monster Battle Arena | モンスターのオートバトル、勝者予想、戦績閲覧、ステータス・スキル編集 |
| Web版経歴書 | 経歴、スキル、ポートフォリオの閲覧 |
| System Monitor | ホスト、プロセス、コンテナ、DB、.NETランタイムなどのリアルタイム監視 |

<img src="./_docs/images/menu.png" alt="KazApp メニュー" width="70%">

## IT案件検索・分析

案件サイトからデータを収集・正規化し、案件本体と技術・条件などのfeature情報を分けてPostgreSQLに保存しています。
クローラーには10サイト分の収集処理を登録しています。

### 案件検索

- 案件タイトル、掲載元サイト、勤務地、勤務形態、報酬範囲による絞り込み
- 言語、フレームワーク・ライブラリ、職能、インフラ、DB、クラウドなどの条件検索
- 古い案件の表示切り替え、条件変更時の自動検索、ページネーション
- 検索結果から掲載元サイトへの遷移

### 案件分析

- 都道府県別の勤務形態
- 技術・職能などのカテゴリ別の採用状況と報酬レンジ
- 掲載元サイトごとの保存件数、収集済みページIDの範囲、保存率（運用者向け）

集計処理は主にSQLで行い、ReactとNivoで可視化しています。

<img src="./_docs/images/jobSearch.png" alt="IT案件検索" width="48%"> <img src="./_docs/images/jobAnalyze.png" alt="IT案件分析" width="48%">

## Guitar Gallery

メーカーごとに異なるスペック表記を共通モデルに正規化し、ギターを横断的に検索できるWebアプリです。

- メーカー、ギター名、シリーズ、カラー、ボディ材、価格帯での検索
- 条件変更時の自動検索、ソート、ページネーション
- ギターの詳細モーダルおよび個別詳細ページ
- PC・モバイル向けの画面構成
- 個別詳細ページのURLを含むサイトマップの生成

### 収集対象

以下はクローラーの登録状況です。ESPの通常モデルとシグネイチャーモデルを別の収集処理として扱っており、
21メーカー・ブランドに対して22の収集処理を登録しています。

B.C.Rich / Caparison / CHARVEL / DEAN / ESP / Fender / FUJIGEN / Gibson /
GRETSCH / Ibanez / Jackson / KIESEL / Killer / MAYONES / Momose / MusicMan /
PRS / SCHECTER / .strandberg / TOM ANDERSON / ZEMAITIS

<img src="./_docs/images/guitars2.png" alt="ギター検索" width="48%"> <img src="./_docs/images/guitarModal.png" alt="ギター詳細モーダル" width="48%">

## Monster Battle Arena

ランダムに選出されたモンスターの勝者を予想する、ブラウザ上のオートバトルゲームです。

- 最大6体によるバトルと、モンスターごとに異なるステータス・スキル構成
- 属性攻撃、状態異常、回復などの行動と、組み合わせに応じた配当倍率
- ユーザーページ、ゲーム内通貨でのアイテム購入
- モンスターのステータス・スキル編集および初期化
- 戦績・試合結果の保存と閲覧
- C#バッチによる自動バトル（1回の起動につき10戦の戦績を記録）

バトルのロジックはC#側に実装し、画面表示はReactで行います。
定期バッチでもAPI側のバトル用ドメインロジックを再利用しています。

<img src="./_docs/images/monsterBattle.png" alt="オートバトル画面" width="48%"> <img src="./_docs/images/battleReport.png" alt="戦績画面" width="48%">

## Web版経歴書

プロフィール、スキル、使用ツール、職務経歴、ポートフォリオなどを閲覧できるページです。

<img src="./_docs/images/career.png" alt="Web版経歴書" width="48%"> <img src="./_docs/images/careerModal.png" alt="経歴書の詳細情報" width="48%">

## System Monitor

.NET 8 Worker Serviceが各コンポーネントのメトリクスを収集し、PrivateApiを経由してSignalRでReactへ配信します。
収集周期は1秒を目標とし、画面では直近30回分の受信データを保持します。

```text
監視対象 → Collector → MetricWorker → PrivateApi → SignalR Hub → React / Nivo
```

### メトリクス収集

| 監視対象 | 主な収集指標 |
| --- | --- |
| ホスト | CPU、メモリ、Swap、ディスク容量・I/O、ネットワーク |
| プロセス | CPU使用率・メモリ使用率の上位10件 |
| .NETランタイム（Monitor自身） | GC、ヒープサイズ、スレッドプール |
| PostgreSQL | キャッシュヒット率、コミット・ロールバック数、一時ファイル書き込み量、デッドロック数 |
| nginx | 接続数、リクエスト数などの `stub_status` 指標 |
| Docker | 対象コンテナのCPU、メモリ、ネットワークI/O |

ホストの情報はPerformanceStatisticsやOS別のプロセス収集処理を用いて取得します。
取得対象は実行環境と設定に依存し、本番設定ではホストのネットワークとディスク容量の収集を無効にしています。

### 監視画面

| タブ | 主な表示内容 |
| --- | --- |
| Top | 収集日時、受信指標数、CPU・メモリ |
| Host | ホストのリソース使用状況 |
| Process | CPU・メモリ使用率ランキング |
| Self | Monitor自身の.NETランタイム指標 |
| Database | PostgreSQL統計値とキャッシュヒット率 |
| Docker | public-api、private-api、nginx、monitorのCPU・メモリ使用状況 |

現在はリアルタイムのメトリクス収集・配信・表示が中心です。
従来のAPI例外通知・バッチ異常通知は、System Monitorとは別の仕組みで実装しています。

## 技術スタック

| 分類 | 技術 |
| --- | --- |
| Frontend | React 18、TypeScript、JavaScript、Vite 5、styled-components、Nivo（Bar / Line） |
| Backend | C# / ASP.NET Core 8、REST API、.NET 8 Worker Service、SignalR |
| データアクセス | Dapper、Npgsql、sqlx |
| データ収集・バッチ | Go 1.26.1、colly、chromedp、C#、cron |
| Database | PostgreSQL 17 |
| 監視・ログ・通知 | PerformanceStatistics、Docker Engine API、nginx stub_status、Serilog、Discord |
| Infrastructure | Docker Compose、nginx、Let's Encrypt / Certbot、Linux VPS |
| デプロイ | GitHub Actions、SSH、シェルスクリプト |

## システム構成

```mermaid
flowchart LR
    Client["ブラウザ / API利用者"] --> Nginx["nginx（HTTPS）"]
    Nginx -->|Web UI| UI["React SPA"]
    Nginx -->|REST /public/v1| Public["PublicApi"]
    Nginx -->|REST /api| Private["PrivateApi"]
    Nginx <-->|SignalR /hubs/monitor| Private
    Public --> DB[("PostgreSQL")]
    Private --> DB
    Monitor["Monitor Worker"] -->|メトリクス配信| Private
    Monitor -->|統計取得| DB
    Targets["ホスト / Docker / nginx"] -->|指標収集| Monitor
    Sources["ギターメーカー / 案件サイト"] --> Crawler["Go クローラー"]
    Crawler --> DB
    Battle["C# AutoBattle"] --> DB
    DB --> Ops["Go 運用バッチ"]
    Ops --> Notify["Discord通知 / DBバックアップ"]
```

本番ではnginxがTLSを終端し、Reactのビルド済み静的ファイルを配信します。
開発環境ではnginxからVite開発サーバーへリバースプロキシします。

PublicApiは公開データ取得用、PrivateApiはWebアプリ向けのAPI・SignalR配信用です。

## 設計・実装の特徴

### データ収集基盤

収集 → 正規化 → DB保存 → API → 検索・集計 → 表示、という一連のデータ処理を構築しています。

Goのクローラーでは `Scraper[T]`、`PageProvider`、`ModelParser[T]` を使用して、
共通処理とサイト固有の実装を分けています。静的ページはcolly、動的ページはchromedpを利用します。
並列数は環境変数で設定し、巡回するURLは各サイトの実装で決めます。

- 収集先の登録は各サービスのコードを参照してください。[ギター](batch/goBatch/internal/crawler/service/guitar.go) / [IT案件](batch/goBatch/internal/crawler/service/job.go)
- 共通スクレイピング処理とサイト別実装は同じディレクトリにあります。[scraper](batch/goBatch/internal/crawler/scraper)

### API・DB・フロントエンド

- C#のController、Service、DBアクセス処理を分離し、SQL文は各APIプロジェクトの `Sql/` に配置。
- DTOで検索条件・レスポンスを表現。ギター・案件の一覧取得ではページネーションに対応。
- 案件本体とfeature情報を分離し、PostgreSQLで絞り込み・集計を実施。
- Reactのページ・共通コンポーネント・Hooks・APIクライアントを分けて実装。
- System MonitorではCollectorをインターフェイスで抽象化し、DIでWorkerに注入。

### バッチ・運用

| バッチサービス | 実行時刻（JST） | 内容 |
| --- | --- | --- |
| batch-monitor | 09:00 | バッチ実行ログに基づく異常・未実行の検知とDiscord通知 |
| batch-job-crawler | 10:00 | IT案件を収集し、DBに保存 |
| batch-auto-battle | 20:01 | 自動バトルと戦績の保存 |
| batch-db-archiver | 20:30 | pg_dumpによるDBバックアップ、30日より古いバックアップの削除 |
| batch-guitar-crawler | 21:01 | ギター情報の収集・保存 |

- PublicApi・PrivateApiで共通の例外処理、Serilogによるログ記録、Discordへの例外通知を実装。
- Docker Composeでサービスを管理。一部サービスのコンテナログにサイズ・世代制限を設定。
- Certbotによる証明書更新処理を定期実行。
- `develop` から `main` へのPRを通じて変更を反映。mainへのpushまたは手動実行を契機に、
  GitHub ActionsからVPSへSSH接続し、`deploy.sh` を実行。
- デプロイ時にDB起動、サイトマップ生成、コンテナのビルド・起動、コンテナ状態確認を実施。

## リポジトリ構成

| パス | 内容 |
| --- | --- |
| [frontend/](frontend) | React SPA、画面・グラフ、サイトマップ生成スクリプト |
| [backend/PublicApi/](backend/PublicApi) | ギター情報を取得する公開REST API |
| [backend/PrivateApi/](backend/PrivateApi) | 案件検索・分析、ゲーム、アプリ向けAPI、SignalR Hub |
| [backend/CSLib/](backend/CSLib) | DBアクセス、定数、ログ、例外処理、通知などの共通ライブラリ |
| [backend/Monitor/](backend/Monitor) | メトリクス収集用の常駐Worker |
| [batch/goBatch/](batch/goBatch) | クローラー、バッチ監視、DBアーカイブ |
| [batch/AutoBattle/](batch/AutoBattle) | モンスターバトルの定期実行 |
| [infrastructure/](infrastructure) | nginx設定、DB初期化SQLなど |
| [_docs/](./_docs) | 設計・運用メモ、スクリーンショット |
| [compose.base.yaml](compose.base.yaml) / [compose.dev.yaml](compose.dev.yaml) / [compose.prod.yaml](compose.prod.yaml) | Composeの共通・開発・本番設定 |
| [deploy.sh](deploy.sh) | VPSでのデプロイスクリプト |

## 開発環境・起動方法

### Docker Compose（開発環境）

開発環境ではコンテナ内にPostgreSQLを起動せず、ホスト側の開発用PostgreSQLへ接続します。
本番環境ではPostgreSQLコンテナと永続ボリュームを使用します。

### 個別起動・確認

Dockerを使わず個別に確認する場合は、対象プロジェクトの接続先や環境設定を別途用意し、
各常駐プロセスを別のターミナルで実行してください。
C#のローカルDB接続には `ConnectionStrings:DefaultConnection` を設定します。

```bash
# Frontend（frontend/ で実行）
npm ci
npm run dev
npm run build

# C#（リポジトリルートで実行）
dotnet build backend/KazApi.sln
dotnet run --project backend/PublicApi -- --urls http://localhost:7170
dotnet run --project backend/PrivateApi -- --urls http://localhost:5000
dotnet run --project backend/Monitor

# Go（batch/goBatch/ で実行）
go build ./...
go test ./...
```

Viteの単体開発サーバーは `/public`、`/api`、`/hubs` をローカルのAPIに転送する設定です。
Monitorのローカル起動時は `ApiSettings:BaseUrl` をPrivateApiの接続先に設定してください。
DBが必要な処理の実行・テストには開発用DBを使います。

## Guitar Data API

ギター情報を取得するGET専用の公開REST APIです。レスポンスはJSONです。

### エンドポイント

| メソッド | パス | 内容 |
| --- | --- | --- |
| GET | `/public/v1/guitars` | ギターの検索・一覧取得 |
| GET | `/public/v1/makers` | メーカーの選択肢 |
| GET | `/public/v1/series?makerCd={code}` | 指定メーカーのシリーズの選択肢 |
| GET | `/public/v1/Colors` | カラーの選択肢 |
| GET | `/public/v1/bodyMaterials` | ボディ材の選択肢 |

### ギター検索のクエリパラメータ

| パラメータ | 型 | 内容 |
| --- | --- | --- |
| makerCd | int | メーカーコード（0〜50） |
| name | string | ギター名（部分一致、最大100文字） |
| series | string | シリーズ名（部分一致、最大100文字） |
| colorCd | int | カラー分類コード（0〜99） |
| color | string | カラーの名称（完全一致、最大200文字） |
| bodyMaterialTopCd | int | ボディトップ材コード（0〜99） |
| bodyMaterialBackCd | int | ボディバック材コード（0〜99） |
| minPrice | int | 最低価格（円、-3〜2,147,483,647） |
| maxPrice | int | 最高価格（円、-3〜2,147,483,647） |
| sort | string | `maker` / `name` / `price`（未指定・その他の値は名前の昇順） |
| order | string | `sort` 指定時の並び順。`DESC` で降順、既定は `ASC` |
| page | int | ページ番号（1〜50、既定値は1） |
| pageSize | int | 1ページの件数（10〜100、既定値は50） |

ギター検索の条件は任意です。条件未指定でもページ単位の一覧が取得できます。
数値の絞り込み条件に0を指定すると、その条件は適用されません。
クローラーは、価格がオープン価格の場合に `-1`、未定義の場合に `-2`、解析できなかった場合に `-3` を使います。
`name` と `series` は大文字・小文字を区別せず検索します。
検索総件数は `totalCount`、各ページのギター情報は `guitars` に含まれます。
パラメータの検証範囲は [GuitarsRequest](backend/PublicApi/RequestDtos/GuitarsRequest.cs) を参照してください。

### リクエスト例

```http
GET /public/v1/guitars?name=Strat&sort=price&order=ASC&page=1&pageSize=25
```

### レスポンス

検索条件に一致するギターがない場合は、空の `guitars` 配列を返します。

```json
{
  "totalCount": 0,
  "page": 1,
  "pageSize": 25,
  "totalPages": 0,
  "hasPrev": false,
  "hasNext": false,
  "guitars": []
}
```

ギター情報には `maker`（数値コード）、`makerName`、`name`、`color`、価格、
材質、ピックアップ、スケール長などが含まれます。
詳細は [GuitarResponse](backend/PublicApi/ResponseDtos/GuitarResponse.cs) を参照してください。