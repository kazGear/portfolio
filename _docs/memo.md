# docker 起動
# 開発（ローカル）

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml up --build --detach

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml --profile batch up --build -d(バッチ起動)

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml ps(生存確認用)

docker compose --env-file .env.dev -f compose.base.yaml -f compose.dev.yaml down

# 本番（VPS）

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

# docker 基本操作

docker compose up -d
docker compose down
docker compose ps
docker compose logs ... (> xxx.log でコンテナ外部にファイル出力可能)
docker compose exec
docker compose build
docker images
docker volume ls
docker volume prune

# linux 基本操作

ls
cd
pwd
cat
grep
find
tail
less

# ClaudeCode

cd C:\repository\portfolio
claude

/clear	会話履歴をリセットしてコンテキストをゼロにする
/compact 会話を要約してコンテキストウィンドウを節約する
/rewind 以前のチェックポイントに戻る
/help 利用できるコマンドを表示する
/init 自動生成

CLAUDE.md で Claude に記憶させる。一度書いておけば、以降は何も説明しなくていい。

# todos

- EC・商品系サービスの検討(トレンド、価格遷移、在庫等様々な分析)
- 技術分析サービスの検討（実現可能かどうかから検討）
- 監視ダッシュボードサービスの検討(各サービスが生きてるか、実行されてるか確認するもの)
- モンスター画像 差し替え（約80件、背景透過png）
- ギターカラー分類バッチ（スタッシュに逃がしている）
- Webゲーム制作（猫剣劇）
- ソリューション内PJのドメインによる再分割、整理
Monster：モンスター、スキル、状態異常、戦闘処理、関連DTO・サービス。PrivateApiとAutoBattleの両方から利用。
User：ユーザー、ログイン、認証、ユーザー関連DTO・サービス。
Guitar：PublicApiにあるギター関連Controllerは入口側に残し、検索サービスを切り出す。DBアクセスはRepositoryを利用。
Job：PrivateApiのJobControllerとJobServiceに対応する求人検索機能。MonsterやUserとは独立したドメインとして扱うのが自然です。
Batch：実行可能プロジェクトとして残し、Monsterなど必要なドメインライブラリを参照。バッチの実行処理と、再利用する業務ルールを分ける。
SystemMonitor：機能の責任範囲を独立させ、実装時に専用プロジェクトとして追加。

この構成では、PrivateApiはMonster／User／Job、PublicApiはGuitar、BatchはMonsterなどのライブラリを参照します。CSLibとRepositoryは共通プロジェクトとして現状維持できます。

注意点

今のPrivateApiでは、ServiceとDTOが PrivateApi 名前空間にまとまり、Controllerや共通ログ処理もそこを参照しています。
 移すときに、DTOを各ドメインへ振り分け、API共通のログ・認証・フィルターと業務機能を分ける必要があります。Repositoryは残せますが、そのSQL群をドメインごとのプロジェクトへ分けない限り、DB処理のプロジェクト境界は引き続きRepository内に残ります。
また、Batchは現在PrivateApiを参照しているため、MonsterやBattleの処理を切り出した後は、Batchからそのライブラリを直接参照する形に変えるのがよさそうです。
なお、CommonService、BattleReportService、ShopService、EditServiceなどは、名前だけで無理に共通プロジェクトへまとめず、実際に扱う業務データに応じて所属を決めるのがよいです。現時点の構成からは、求人機能を含めた上記の分割が第一案です。
