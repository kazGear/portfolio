# docker 起動
## 開発（ローカル）

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml up -d

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml --profile batch up --build -d(バッチ起動)

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml ps(生存確認用)

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml down

開発用の .NET コンテナは、Visual Studio が Debug 構成でビルドした `bin/Debug/net8.0` の DLL を起動する。
APIサービスは `web-api` で、`backend/WebApi/bin/Debug/net8.0/WebApi.dll` を起動する。
初回や成果物を削除した後は、Visual Studio で `backend/KazApi.sln` を開き、`Ctrl+Shift+B` を押してから
`up -d` を実行する。

C# を修正したときは、同じショートカットでビルドし、成功後に起動中のコンテナを再起動する。

```powershell
docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml restart
```

停止済みのコンテナは `start`、`down` で削除済みなら `up -d` で起動する。
React は Vite のホットリロードで反映する。初回やロックファイル変更後の起動時に `npm ci` を実行する。

C#バッチのサービス名は `batch`。手動実行は `dotnet run --project batch/Batch -- auto-battle`。
Visual Studioでは `Batch` をスタートアップに選び、`AutoBattle` プロファイルを使う。

## Goバッチの起動

### ローカルで直接実行（PowerShell）

リポジトリルートから `batch/goBatch` に移動し、`ENV_FILE` にルートの `.env.dev` を指定する。
`DB_HOST` がDocker用の `host.docker.internal` で、同じWindows上のPostgreSQLへ接続する場合は、
`$env:DB_HOST = '127.0.0.1'` で上書きする。既に設定されている環境変数はファイルより優先される。

```powershell
Set-Location batch/goBatch
$env:ENV_FILE = (Resolve-Path ../../.env.dev).Path

# 実行したいコマンドを1つ選ぶ
go run ./cmd/guitar        # ギター収集
go run ./cmd/job           # 案件収集
go run ./cmd/batchMonitor  # バッチ異常のDiscord通知
go run ./cmd/dbArchiver    # PostgreSQLバックアップ
```

- クローラーは `PARALLEL_COUNT_GUITAR` または `PARALLEL_COUNT_JOB` を使用する。
  動的ページを取得する場合はブラウザーが必要。Linuxでは `/usr/bin/chromium` を使用する。
- 監視バッチは `DISCORD_WEBHOOK_URL` を使用し、異常があれば実際に通知する。
- DBアーカイブはPATH上の `pg_dump` を使い、実行環境の `/app/backup` に保存する。
  ローカルでの保存先を用意しづらい場合は、下記のDocker実行を使う。

### ローカルDockerで実行（PowerShell）

リポジトリルートで実行する。開発用Composeは `.env.dev` のDB設定を各コンテナに渡す。
同じWindows上のPostgreSQLに接続する場合、Docker側の `DB_HOST` は
`host.docker.internal` を使用する。前項で一時的に `DB_HOST` を上書きした場合は、
元の値に戻すか別のPowerShellで実行する。

```powershell
$goBatchCompose = @('--env-file', '.env.dev', '-f', 'compose.base.yaml', '-f', 'compose.dev.yaml')

# cronを待たずに単発実行する。実行したいコマンドを1つ選ぶ
docker compose @goBatchCompose run --rm --no-deps --entrypoint /app/guitar batch-guitar-crawler
docker compose @goBatchCompose run --rm --no-deps --entrypoint /app/job batch-job-crawler
docker compose @goBatchCompose run --rm --no-deps --entrypoint /app/batchMonitor batch-monitor
docker compose @goBatchCompose run --rm --no-deps --entrypoint /app/dbArchiver batch-db-archiver
```

単発実行でソース変更を反映するときは `run` に `--build` を付ける。
DBアーカイブの出力はホストの `infrastructure/db/backup/` に残る。
開発用イメージにはChromiumが入っていないため、動的ページを取得する場合は追加が必要。

cronで定期実行する場合は、対象のサービスを起動する。例えばギター収集なら以下のとおり。

```powershell
docker compose @goBatchCompose up --build -d batch-guitar-crawler
docker compose @goBatchCompose logs -f batch-guitar-crawler
```

この起動方法ではcronが常駐する。収集処理は `batch/goBatch/cron/` に記載された時刻に始まる。

## 本番（VPS）

GitHub ActionsのSSH処理は、`git pull origin main` の成功後に更新済みの `deploy.sh` を起動する。
VPSで手動デプロイする場合も、リポジトリルートで同じ順に実行する。

```bash
git pull origin main && bash ./deploy.sh
```

統合への初回切り替えでは、未配置のWebApi設定を旧PrivateApiから引き継ぐ。
新サービスの起動確認後に旧APIコンテナを削除する。

docker compose --env-file .env.prod -f compose.base.yaml -f compose.prod.yaml up --build --detach

docker compose --env-file .env.prod -f compose.base.yaml -f compose.prod.yaml ps(生存確認用)

docker compose --env-file .env.prod -f compose.base.yaml -f compose.prod.yaml down

# 開発

win側で行う。動作確認、リリース前の確認は,wsl + docker
git管理はC:/repository/portfolio

# CI/CD

```
① developへ切り替え
       ↓
② ファイル変更
       ↓
③ Commit to develop
       ↓
④ Push origin
       ↓
⑤ GitHubでPR作成
       ↓
⑥ develop → main
       ↓
⑦ Merge（デプロイ）
```

```
開発者
  │
  ├── developで開発
  ├── commit
  ├── push
  └── PR → main
          │
          ▼
     GitHub Actions
          │
          ▼
         VPS
          │
          ├── 最新ソース取得
          ├── Docker Build
          └── 起動
```

```
┌────────────────┐
│ Local PC       │
│                │
│ develop        │
└───────┬────────┘
        │
        │ Pull Request / merge <<< deployトリガ
        ▼
┌────────────────┐
│ GitHub         │
│                │
│ main           │
└───────┬────────┘
        │
        │ GitHub Actions
        │ SSH
        ▼
┌────────────────┐
│ VPS            │
│                │
│ git pull       │
│ docker compose │
│ build/up       │
└────────────────┘
```

# C#バッチを叩く

swaggerから実行

# C#デバック + wsl + docker ※VSのF5で実行しないこと。

api（ASP.NET コンテナ）が Up になっていればOK。

「プロセスにアタッチ」で Docker の dotnet プロセスに接続する。
VSで、デバッグ → プロセスにアタッチ

「接続対象」を Docker に変更
プロセス一ｘ覧にこういうのが出る：dotnet  (KazApi.dll)
これが Docker の中で動いている ASP.NET API。
これを選んで「アタッチ」
エンジン選択は、マネージド（Unix 用 .NET Core）

# guitarCrawler

処理の流れは基本的に抽象化してあるため、具体的な処理を追加したい場合、具体的な処理をするファイルを追加すること。フレーム部分は基本的に修正する必要はない。
例：
fenderのギターをスクレイプしたい >>> scraper_guitar_fender.go を追加する。
gibsonのギターをスクレイプしたい >>> scraper_guitar_gibson.go を追加する。

scraper_guitar.go, scraper.goなど抽象的なファイル名には、抽象化処理、基盤的な処理といった。フレーム部分になる。

・SPA判定基準
1. ページソース（Ctrl+U）にデータがあるか？ 注：初手で分析するのが重要
スペックがある、画像URLがある、テキストがある
→ colly でOK

2. Elements（F12）にだけデータがあるか？
ソースには無いのに Elements にはある
→ JS で生成 → chromedp 必須? or networkタブ分析

3. XHR の中に “データ取得系” があるか？
/api/... /json/... /graphql, xhr, fetch
→ SPA or 動的 → chromedp

# react 起動

npm run dev -- --mode dev（開発モード、.env.devが在る前提）
プロジェクトルート（package.json がある場所）で実行。

npm run build -- --mode prod（本番、.env.prodが在る前提）

package.json の script に "dev": "vite --mode dev", "build": "vite build --mode prod" の設定していれば、-- --mode dev 等のコマンド入力は不要。

## sitemap

`npm run build` の最後に `frontend/scripts/generate-sitemap.mjs` が実行され、`dist/sitemap.xml` を生成する。Docker の本番ビルドも同じコマンドを実行するため、デプロイ時に自動公開される。

対象は `src/App.jsx` の公開ルート。ログイン必須・エラー画面はスクリプトの `nonIndexableRoutes` から除外する。新しい非公開画面を追加した場合は同じ除外リストに追加する。

# README スクショ

- htmlで書く。
画像を保存しておき、img src=... で読み込む。

- ローカルでREADMEを書いてgit pushする運用

```
repository
├ README.md
└ docs
   └ images
      └ gallery.png

！［Guitar Gallery］（../_docs/images/guitars.png）※記号は全部半角で
```
と書く方法が一般的？(サイズ調整はできない)

- GIFは意外と簡単らしい。
一番おすすめ（Windows）ScreenToGif
無料で神ソフト。

できることは
録画、不要部分を削除、フレーム削除、速度変更、GIF保存

例えば

検索条件を入力
↓
検索ボタン
↓
カード一覧表示
↓
詳細を開く

これを5秒くらい録画するだけ。

# crontab

最後は改行で終了すること。.....\nで終わる必要がある。
windowsの改行（CRLF）が混ざるとcronが起動しない。
分   時   日   月   曜日
0    20   *    *    *    <- 20時に一回実行
* * * * * は1分ごとに実行。

# docker DB 初期化ファイル作成

powerShellで、

pg_dump -U postgres -h localhost -p 5432 -d kaz_app --no-owner --no-privileges -f C:\repository\portfolio\infrastructure\db\init\init.sql

DBを削除、再作成してから
pg_restore -h localhost -p 5432 -U postgres -d kaz_app .\infrastructure\db\backup\kaz_app_yyyymmdd_hhmmss.dump

# docker コンテナ内の確認

「Failed to fetch ＝ fetchの問題とは限らない」
「まずAPIが本当に起動しているか確認する」
「docker logs は最初に見る」
「コンテナ内から curl すると切り分けが速い」

コンテナ一覧を見る
docker compose ps
NAME（コンテナ名） を見る。

コンテナに入る
docker exec -it コンテナ名 bash

ログ確認
docker logs コンテナ名
docker compose --env-file .env.prod -f compose.base.yaml -f compose.prod.yaml logs --tail=200 {サービス名}

VPSでバッチを手動実行
docker compose \
  --env-file .env.prod \
  -f compose.base.yaml \
  -f compose.prod.yaml \
  exec {サービス名} {コマンド}

例:
docker compose \
  --env-file .env.prod \
  -f compose.base.yaml \
  -f compose.prod.yaml \
  exec batch-guitar-crawler ./guitar

# ClaudeCode

cd C:\repository\portfolio
claude

/clear	会話履歴をリセットしてコンテキストをゼロにする
/compact 会話を要約してコンテキストウィンドウを節約する
/rewind 以前のチェックポイントに戻る
/help 利用できるコマンドを表示する
/init 自動生成

CLAUDE.md で Claude に記憶させる。一度書いておけば、以降は何も説明しなくていい。

# 自動テスト

dotnet test ./UnitTests.csproj

## APIの結合テスト

ローカルのPostgreSQL 17を使用する。初回だけ、DB管理ユーザーで以下を実行する。

```sql
CREATE ROLE kaz_app_test LOGIN;
```

psqlで `\password kaz_app_test` を実行し、専用ユーザーのパスワードを設定する。

```sql
CREATE DATABASE kaz_app_test OWNER kaz_app_test;
REVOKE CONNECT ON DATABASE kaz_app_test FROM PUBLIC;
```

開発DBからテーブルなどの定義を取り出し、空の専用DBに反映する。

```powershell
$devDbUser = '開発DBユーザー名'
$testSchemaDump = Join-Path $env:TEMP "kaz-app-test-schema-$([Guid]::NewGuid()).sql"

pg_dump --schema-only --no-owner --no-privileges `
    -h 127.0.0.1 -p 5432 -U $devDbUser -d kaz_app -f $testSchemaDump
psql -X -v ON_ERROR_STOP=1 --single-transaction `
    -h 127.0.0.1 -p 5432 -U kaz_app_test -d kaz_app_test -f $testSchemaDump
```

以降、開発DBの定義を変えた場合は同じDDL変更を専用DBにも適用する。

Visual Studioで `IntegrationTests` プロジェクトのユーザーシークレットを開き、接続情報を設定する。

```json
{
  "ConnectionStrings": {
    "IntegrationTests": "Host=127.0.0.1;Port=5432;Database=kaz_app_test;Username=kaz_app_test;Password=<専用ユーザーのパスワード>"
  }
}
```

設定後は、Visual Studioのテストエクスプローラーで `IntegrationTests` を実行する。
コマンドで実行する場合はリポジトリのルートから実行する。

```powershell
dotnet test backend/IntegrationTests/IntegrationTests.csproj
```

Dockerや画面の起動は不要。実行開始時に、テストが書き込むテーブルを1回だけ `TRUNCATE` する。
対象は `m_code`、`m_user`、`t_my_item`、`m_available_stores`。
テストが書き込むテーブルを増やす場合は初期化対象にも追加する。
各ケースは必要なテストデータを用意する。クラスは同じDB上で並列実行できるため、
データが競合するテストは同じコレクションにまとめる。
同じ専用DBを使う別のテスト実行は、実行中のテストが終了してから開始する。
