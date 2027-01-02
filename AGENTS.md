# AGENTS.md

This file provides guidance to Codex (Codex.ai/code) when working with code in this repository.

## 作業方針

基本方針

指定していない変更は実施しない、例えばメソッドAを修正してと依頼があれば、そこ以外は許可なしに変更しない。
保守性・拡張性・可読性重視する。
既存の設計や実装方針を尊重する。既存のものに明確に問題がある場合は指摘する。
変更範囲は必要最小限にする。
シンプルで分かりやすい実装を優先する。
過剰な抽象化や複雑化を避ける。
1行は原則として100文字以内に制限する。
メソッドチェーンが長くなる場合には、適切に分割する。
3項演算子のネストは禁止。
コードの各行について、文脈や役割等が異なるコードは空行を挟んで読み安くすること。

開発プロセス

実装前に関連する既存コードを調査する。
既存の処理フローや依存関係を把握してから変更する。
要件や仕様が不明確な場合は、独断で決定せず確認する。
設計に影響する変更は、実装前に方針を説明する。
実装後は可能な限りビルドを実施する。
作業完了時には変更内容と検証結果を報告する。

設計・実装

クラスやコンポーネントの責務を明確にする。
適切な責務分離と依存関係を意識する。
DIなど、各技術の標準的な設計手法を活用する。
重複した処理やロジックは適切に共通化する。
インターフェースや抽象化は必要性を考慮して導入する。
エラー処理やリソース管理を適切に行う。
型安全性を重視する。
引数にoutキーワードを使用して変数を出力しない。

データ・インフラ

DB設計やSQLはデータ量と実行効率を考慮する。
トランザクションやデータ整合性を適切に管理する。
Dockerなどの実行環境は既存構成を尊重する。
環境ごとの差異は適切に設定で管理する。
ログや監視情報の取り扱いにも配慮する。

セキュリティ

セキュリティを常に意識して実装する。
外部からの入力を信用しない。
認証・認可・入力検証を適切に行う。
秘密情報や認証情報をソースコードやログに含めない。
セキュリティ上の問題を発見した場合は報告する。

<!-- テスト・品質

新規機能や変更箇所には適切なテストを検討する。
正常系だけでなく異常系も考慮する。
既存機能への影響を確認する。
テストやビルドで問題が発生した場合は原因を調査する。
実行していない検証を実施済みと報告しない。 -->

変更管理

依頼範囲外の変更は原則として行わない。
既存仕様を独断で変更しない。
不必要なライブラリやパッケージを追加しない。
変更箇所のコミットはしない。
破壊的な操作は事前に確認する。

作業報告

作業完了時には以下を報告する。

実施した変更の概要
変更したファイル
設計上の判断や変更理由
ビルド・テストの実行結果
残っている課題や懸念事項
不確実な情報は断定せず、事実と推測を区別する。

コードの可読性

エディタの左右2分割表示でも、コード全体を容易に把握できることを重視する。
1行は原則60文字以内、最大80文字を目安とする。
インデントを含めた文字数で判断する。
メソッドは原則20〜30行とし、1画面に収まる長さを目指す。
ネストは原則3段以内とする。
横スクロールを必要とする記述を極力避ける。
長い引数リストや条件式、メソッドチェーンは適宜改行する。
文字数削減を目的とした変数名やメソッド名の省略は避ける。
行数削減のみを目的とした不必要なメソッド分割は行わない。
数値的な制限よりも、責務の明確さと可読性を優先する。
本ポリシーは厳格な制約ではなく、設計・実装時の指針とする。

## リポジトリ概要

複数のWebサービス（Monster Battle Arena / Guitar Gallery / web版経歴書 / 案件検索・分析）を
1つのプラットフォームへ統合するモノレポ。フロントエンド、API、常駐監視ワーカー、Go / C# バッチの複数ランタイムが同居する。

| ディレクトリ | 技術 | 役割 |
| --- | --- | --- |
| `frontend/` | React 18 + Vite + TypeScript + styled-components | SPA（全サービス共通のUI） |
| `backend/WebApi/` | ASP.NET Core 8 (net8.0) | 公開REST API（`/public/v1/...`）、アプリ用API（`/api/...`）、SignalR |
| `backend/CSLib/` | C# クラスライブラリ | 共通基盤（ログ・通知・例外・定数）とDapper+NpgsqlのDBアクセス |
| `backend/Monitor/` | .NET 8 Worker Service | ホスト、Docker、PostgreSQL、nginx、自身の.NETランタイムを監視し、WebApi経由でメトリクス／イベントを配信 |
| `batch/goBatch/` | Go 1.26（モジュール `github.com/kazGear/portfolio/goBatch`） | スクレイピング・バッチ監視・DBアーカイブ |
| `batch/Batch/` | C# コンソール | 引数でジョブを選択するバッチ（DomainとWebApiを参照） |
| `infrastructure/` | nginx, PostgreSQL 17 初期化SQL | リバースプロキシ、DB init |

`go.work` はルートから `./batch/goBatch` を参照するためのもの。C#は `backend/KazApi.sln`。

## よく使うコマンド

### Docker（推奨の起動方法）

```bash
# 開発
docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml up --build --detach
docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml ps
docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml down

# 本番（VPS。通常は ./deploy.sh 経由）
docker compose --env-file .env.prod -f compose.base.yaml -f compose.prod.yaml up --build --detach
```

`compose.base.yaml`（共通サービス、ネットワーク、ログ設定、TZ）に `compose.dev.yaml` / `compose.prod.yaml` を
必ず重ねて指定する。単体では起動しない。

開発用Composeでは `db` サービスが無効になっている。`.env.dev` の `DB_*` に、
コンテナから接続できるローカルのPostgreSQLを指定する。nginxの入口は `https://localhost:8443` で、
`http://localhost:8080` からHTTPSに転送される。証明書と秘密鍵は `certs/local/` に配置する。

ログ・切り分け:

```bash
docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml logs --tail=200 <service>
docker exec -it <container> bash
```

開発用のバッチと `sitemap-generator` は `batch` プロファイルに属する。
ギタークローラーをcronを待たずに実行するには、以下のコマンドを使う。

```bash
docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml run --rm \
  batch-guitar-crawler ./guitar
```

Linuxで動的ページを取得する処理は `/usr/bin/chromium` を使う。GoバッチのDockerfileは
本番用でChromiumをインストールする。開発用イメージで動的ページを取得する場合はChromiumが必要。

### ローカルDockerでのUI回帰確認

- 確認事項は、以下の通り。
- 全画面に遷移し、アクションを起こしたときにエラー画面が表示されないこと。
- ブラウザの未捕捉JavaScript例外を確認する。
- APIの予期しない5xxレスポンスを確認する。
- 表示内容の正当性やレイアウトは検証しない。
- 異常を検知しても原因調査・修正はせず、結果のみ報告する。
- 正常な画面のスクリーンショット取得・解析は不要とする。
- テーブルの更新状況などを確認する必要はない。
- 打鍵テストの依頼時は、開発用Composeを起動し、`https://localhost:8443` のメニューから実際に
  ブラウザーで操作する。起動コマンドの実行直前と最後の打鍵確認直後を記録し、所要時間を報告する。
- 各画面を、一通り確認する。ログインが必要な画面では、依頼時に指定されたローカルアカウントを使う。
- モンスター闘技場は、モンスターを選択し、掛け金欄を空欄にして1試合を確認する。結果表示時には
  モンスター戦績が保存され、勝者がいる場合はユーザーの勝敗も更新される。
- アイテム購入は実行しない。
- 更新操作はローカルDBへの書き込みが許可された場合に実施する。登録・編集などで変更した
  データと結果を記録する。全件初期化など既存データを一括で置き換える操作は個別に確認する。
- 失敗時は、画面名、操作、HTTPステータス、失敗したAPI、関連するコンテナログを報告する。

### frontend

```bash
cd frontend
npm ci
npm run dev      # vite --mode dev  → .env.dev が必要
npm run build    # vite build --mode prod → .env.prod が必要
```

`npm run dev` 単体起動時は `vite.config.ts` の proxy で `/public`、`/api`、`/hubs` を
`localhost:5000` のWebApiへ転送する。
Viteのproxyまたはnginxを経由する構成では、APIのbase URLを空文字にして相対URLを使う。

lint・テストのスクリプトは未設定。`src/App.test.*` / `setupTests.*` / `reportWebVitals.*` は
CRA由来の未使用ファイル。

### backend (C#)

```bash
dotnet build backend/KazApi.sln
dotnet run --project backend/WebApi -- --urls http://localhost:5000
```

C#のテストプロジェクトは存在しない。APIの動作確認には `Development` 環境で有効になるSwaggerを使う。
監視ワーカーの開発起動:

```bash
dotnet run --project backend/Monitor
```

### batch (Go)

```bash
cd batch/goBatch
go build ./...
go test ./...
go test ./internal/crawler/scraper -run TestXxx -v   # 単体テスト指定
go run ./cmd/guitar        # ギタークローラー
go run ./cmd/job           # 案件クローラー
go run ./cmd/batchMonitor  # バッチ異常検知 → Discord通知
go run ./cmd/dbArchiver    # pg_dump によるDBバックアップ
```

テストがあるのは `internal/crawler/scraper/*_test.go` と `pkg/utils/utils_test.go` のみ。

注意: Dockerイメージ（`batch/goBatch/Dockerfile.dev|prod`）は `guitar` / `batchMonitor` /
`dbArchiver` / `job` の4つをビルドする。バッチを追加したらDockerfileと対応する
`cron/*.txt`、`compose.*.yaml` のサービス設定も確認する。

### DB

```powershell
# init.sql の再生成（PowerShell）
pg_dump -U postgres -h localhost -p 5432 -d kaz_app --no-owner --no-privileges -f C:\repository\portfolio\infrastructure\db\init\init.sql

# dumpからのリストア（DBを削除・再作成してから）
pg_restore -h localhost -p 5432 -U postgres -d kaz_app .\infrastructure\db\backup\kaz_app_yyyymmdd_hhmmss.dump
```

`infrastructure/db/init/` は本番Composeの `db` にマウントされ、`pg-data` が空の初期化時に実行される。
上記コマンドはローカルのPostgreSQL（ポート `5432`）を対象としている。

### DBスキーマ

命名は `m_*`（マスタ）/ `t_*`（トランザクション・蓄積データ）。`init.sql` に入っているのは16テーブルで、
モンスターバトル系（`m_monster`, `m_monster_skills`, `m_skill`, `m_item`, `m_shop*`, `m_available_stores`, `m_user`,
`t_battle_result`, `t_my_item`）、コード値マスタ `m_code`、ギター `t_guitars`、
バッチ基盤（`m_batch_config`, `t_batch_execution`）。
`m_monster_origin` / `m_monster_skills_origin` は編集リセット用の初期値。

**案件（Job）系のテーブルは `init.sql` に含まれていない**（`t_jobs`, `t_job_features`,
`t_job_features_created` — Go側が投入、C#側が参照）。空ボリュームから起動したDBでは案件機能が動かないため、
dumpからのリストアか手動DDLが必要。`init.sql` を再生成すれば取り込まれる。

## アーキテクチャ

### リクエストの流れ

```
ブラウザ → nginx(80/443)
             ├ /               → frontend:5173（dev） / ビルド済み静的ファイル（prod）
             ├ /public/v1/     → web-api:5000
             ├ /api/           → web-api:5000
             └ /hubs/monitor   → web-api:5000（SignalR）

web-api → 開発はローカルPostgreSQL / 本番は db:5432（PostgreSQL 17）
```

prodでは `infrastructure/nginx/Dockerfile.prod` が React を multi-stage build して nginx に載せるため、
prodのcomposeに frontend サービスは存在しない。HTTPSはnginxで終端する。
certbotは12時間間隔で証明書の更新を試み、nginxも12時間間隔で設定と証明書を再読み込みする。

監視ワーカーは `/api/monitor/metric` と `/api/monitor/event` にPOSTする。WebApiは
SignalRの `/hubs/monitor` に `ReceiveMetric`（`Metric[]`）と `ReceiveEvent` を配信し、
フロントの `MonitorPage` は `ReceiveMetric` を購読する。

### C# 3層 + SQL分離

`Controller → Service → IDatabase (PostgreSQL / Dapper)`

- SQL文は各APIプロジェクトの `Sql/` フォルダにある `static class XxxSQL` に文字列として集約。
  検索条件は `CreateConditions()` などでSQL断片を組み立て、値は必ず Dapper の `DynamicParameters` でバインドする。
- Controller は `new XxxService(configuration)` で直接生成する（Serviceの DI 登録はしていない）。
- 接続文字列は `backend/CSLib/Database/ConnectionString.cs` の `ConnectionString.Get()` が決定する。
  コンテナ内（`DOTNET_RUNNING_IN_CONTAINER=true`）は `DB_*` 環境変数から組み立て、
  ローカル実行時は `IConfiguration` の `ConnectionStrings:DefaultConnection` を使う。
- ギターと案件の一覧は `TotalCount / Page / PageSize / TotalPages / HasPrev / HasNext + 配列` の形で返す
  （`GuitarsResponse`, `JobsResponse`）。有効なページ番号で最終ページを超えた場合は空配列を返す。
- WebApiとSignalRのJSONはcamelCase。フロントの型定義は各レスポンスのキーに揃える。
- 例外は `CSLib/Middleware/ExceptionHandler.cs`（`ExceptionMiddleware`）で一括処理し、
  Discord通知 + Serilogログ + 500レスポンス（`{ message }`）を返す。
  React StrictModeの二重呼び出し対策として、時刻（時間単位）、パス、例外型、メッセージで重複通知を抑止する。
- WebApiは `Startup` クラス構成（`Program.cs` 内）。JWTとパス別のCORSポリシーもここで設定する。
- コード値（属性・状態・対象種別など）は `m_code` テーブル ＋ `CSLib/Const/C*.cs`（`Enumeration<T>` 派生の
  `static readonly` 定数）の対応で管理。フロントへは `/api/common/FetchElementCode` で配る。

### 認証フロー（既存の実装に合わせること）

`POST /api/auth/login` → `AuthService.AuthenticateUser` → `Jwt.GenerateJwtToken` でトークン発行し、
`UserDTO.Token` として返す → フロントが localStorage（`KEYS.TOKEN`）に保存 →
トークンがある場合、`apiClient` が `Authorization` ヘッダに**生のトークン（`Bearer ` 接頭辞なし）**を載せる →
有効性確認は `POST /api/auth/checkToken` で `Jwt.IsValidToken()` を自前で呼ぶ（`useHooksOfCommon` /
`useHooksOfIndex` から実行）。

`AddJwtBearer` は設定済み。`[Authorize]` の付与はなく、`AuthActionFilter` のグローバル登録も
コメントアウトされている。`checkToken` はフロント側のログイン状態確認で使われており、
このチェックで他のAPIリクエストの認可が強制されるわけではない。
`[Authorize]` を導入する場合は、JWT Bearer設定に合わせて `apiClient` 側のヘッダ形式も見直す。

### Go クローラー（抽象化フレーム + メーカー別実装）

`cmd/<batch>/main.go` → `internal/crawler/service` → `internal/crawler/scraper` → `internal/crawler/repository`

- 共通処理は `scraper_core.go`（並列実行・待機・静的/動的判定）と
  `scraper_core_guitar.go` / `scraper_core_job.go` にある。**フレーム側は基本的に触らない。**
- サイトを追加する場合は `guitar_<maker>.go` / `job_<site>.go` を新規作成し、
  `Scraper[T]` / `PageProvider` / `ModelParser[T]` を実装、
  `service/guitar.go` の `makersFactory()` または `service/job.go` の `jobBoardFactory()` に登録する。
- 静的HTMLは colly、JSレンダリングが必要なページは chromedp を使い分ける。判定手順は `_docs/memo.md` の
  「SPA判定基準」参照。chromedpの起動オプションは `service_core.go` の `createChromedpCtx()` にある。
- 抽出値は `map[string]string` に詰めて受け渡す。キーは `pkg/constants`（`C` エイリアスでimport）の
  定数名（`C.Title`, `C.MinSalaryAtMonth` など）を使い、`BuildModel` がそこからモデルを組む。
  項目を増やすときは constants → model → `repository/sql` の3箇所を揃える。
- 並列数は `PARALLEL_COUNT_GUITAR` / `PARALLEL_COUNT_JOB` で制御する。
  ギターと案件のログは `utils.InitLogger` でバッチごとに設定し、標準エラー出力とファイルに書き込む。
- 案件詳細のURLはサイト別の `CollectLinks()` で収集する。取得方法やページ範囲は各サイトの実装を確認する。
- 各バッチは開始時に `batchLogger` でDBへ開始ログを入れ、`recover()` でpanicを捕まえて
  エラーステータスを記録する。`cmd/batchMonitor` がそのログを見て未実行・異常をDiscord通知する。

### バッチのスケジュール（コンテナ内のcron）

| バッチ | 時刻 | 内容 |
| --- | --- | --- |
| `batch`（`auto-battle` ジョブ） | 20:01 | モンスター自動バトル10回 + 戦績保存 |
| `batch-db-archiver` | 20:30 | DBダンプを `infrastructure/db/backup/` へ |
| `batch-guitar-crawler` | 21:01 | ギター情報クロール |
| `batch-monitor` | 09:00 | バッチ実行状況の異常検知 → Discord |
| `batch-job-crawler` | 10:00 | 案件情報クロール |

Goのcron定義は `batch/goBatch/cron/*.txt` をbind mountし、C#バッチは
`batch/Batch/crontab.txt` をイメージにコピーする。cronファイルはLFで記述し、末尾も改行で終える。
GoバッチとC#バッチの `entrypoint.sh` は `printenv > /etc/environment` を実行してから
cronを前面起動する。cron行は `. /etc/environment` で環境変数を読み込む。

手動実行は `dotnet run --project batch/Batch -- auto-battle`。Visual Studioでは
`Batch` プロジェクトをスタートアップに選び、`AutoBattle` プロファイルでF5を押す。
どちらも設定済みのDBへ戦績を保存する。DBと監視で使うジョブIDは `AutoBattle`。

### frontend

- エントリは `index.html` → `src/main.tsx` → `./App`。**Viteの解決順で `src/App.jsx` が読まれる**
  （`src/App.tsx` はCRA由来の未使用ファイル）。ルーティング追加は `src/App.jsx` の `<Routes>` に対して行う。
- ページは `src/pages/*Page.tsx`、ページ専用の部品は `src/components/<pageName>/`、
  共通部品は `src/components/common/`。クエリパラメータやフェッチのロジックは `src/hooks/useHooksOf*.ts` /
  `useGuitarParams.ts` / `useJobParams.ts` に寄せる。
- API呼び出しは必ず `src/lib/apiClient.ts` の `api.GET/POST/PUT/DELETE` を通す。
  localStorage のトークンを `Authorization` ヘッダに自動付与し、非2xxは `ApiError` を投げる。
  受け側は `useApiErrorHandler`（500系は `/ErrorPage` へ遷移）で処理し、
  最上位は `CommonErrorBoundary` で包む。
- アプリ用APIのURLとSignalRの接続先は `src/lib/Constants.ts` に集約する。色・サイズもここ。
  ギター画面では `config/env.ts` の公開API用base URLからリクエスト先を組み立てる。
  フロントから使うAPIを追加したら、Controller、URLの定義箇所、`src/types/` を揃える。
- スタイルは styled-components。インデントは4スペース（`frontend/.prettierrc`）。
- グラフは案件分析で `@nivo/bar`、監視画面で `@nivo/line` を使う。案件分析は `src/components/JobAnalyzePage/`
  （`ProjectUsageByFeature` / `WorkPlaceByPrefecture` / `SalaryRangeByFeature`）で、
  対応APIは `/api/projectUsageByFeature/get`・`/api/workPlaceByPrefecture/get`・
  `/api/salaryRangeByFeature/get`（いずれも `JobController`）。
  集計は基本SQL側（`JobSQL`）で行い、フロントは描画に寄せる。
  なおこのディレクトリのみPascalCase、他のページ配下は `jobPage/` のようなcamelCase。

## 開発・デプロイフロー

`develop` で作業 → commit → push → GitHubで `develop → main` のPR → merge が通常の流れ。
`.github/workflows/deploy.yml` は `main` へのpushまたは手動実行で起動し、VPSへSSHして `./deploy.sh` を実行する。
SSH処理で `git pull origin main` を実行し、成功後に更新済みの `deploy.sh` を起動する。
`deploy.sh` はDB起動 → サイトマップ生成 →
`docker compose up --build --detach` の順に実行する。
起動後に `portfolio-sitemap-generator-1` を除くコンテナの状態を確認し、`running` 以外があれば `exit 1`。

main に直接pushしない。ローカルのgit管理は `C:/repository/portfolio`、動作確認は WSL + Docker で行う。

## 環境ファイル（すべて .gitignore 対象・コミットしない）

- `.env.dev` / `.env.prod`（ルート）: DB接続、GoバッチのDiscord Webhook・クローラー設定、本番nginxの公開ポート
- `frontend/.env.dev` / `.env.prod`: `VITE_PUBLIC_API_BASE_URL` / `VITE_PRIVATE_API_BASE_URL`
- `backend/*/appsettings*.json`: ローカル実行用の接続文字列、`Jwt:Key`、Discord Webhook
- `**/Properties/launchSettings*.json`（ジョブ引数だけを共有する `batch/Batch` の設定を除く）

新しい環境では必要な環境ファイルを配置する。`infrastructure/db/init/init.sql` はGitで追跡している。
`infrastructure/db/backup/*.dump` は `.gitignore` の対象で、復元に使う場合は別途用意する。

## Docker + Visual Studio でのデバッグ

VSのF5では起動しない。コンテナが Up の状態で
「デバッグ → プロセスにアタッチ」→ 接続対象を Docker → 対象プロジェクトの `dotnet` プロセスを選択 →
エンジンは「マネージド（Unix 用 .NET Core）」。
対象DLLは `WebApi.dll` / `Monitor.dll`。

## その他

- `_docs/memo.md` に運用手順の一次情報（docker操作、cron、pg_dump、SPA判定など）がまとまっている。
  運用手順を変えたらここも更新する。
- コード内のコメント・ログメッセージは日本語。C#/Goともに `=` の位置を揃える整形スタイルが多用されている。
- APIのファイルログは各プロセスの作業ディレクトリの `logs/`（Serilog、日付ローテート）。
  GoクローラーのファイルログはWindowsでは作業ディレクトリの `logs/<種別>/`、
  Linuxでは `/app/portfolio/logs/<種別>/`。本番Composeでは `./logs/guitar` と `./logs/job` に保存される。
