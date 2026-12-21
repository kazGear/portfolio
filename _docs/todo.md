# 検討中
- [ ] ギターカラー判定・更新バッチ
- [ ] 猫剣劇（Unity・2D）

# 優先度：最優先


# 優先度：高
- [ ] バックアップのVPS外への保存
    - 現状：バックアップはVPS上に保存する構成であり、VPS自体の障害に備えた別保管先は未確認。
    - 対象：batch/goBatch/internal/dbArchiver、compose.prod.yaml

- [ ] DBマイグレーション管理の導入
    - 現状：DB初期化SQLは存在するが、稼働中DBに対するスキーマ変更履歴の管理方法が整備されていない。
    - 対象：infrastructure/db、PostgreSQL

- [ ] C#単体テストプロジェクトの構築
    - 現状：C#の単体テストプロジェクトが存在しない。
    - 対象：backend/KazApi.sln、CSLib、PublicApi、PrivateApi、Monitor

- [ ] バトル結果のサーバー側管理
    - 現状：勝者、倍率、賭け金などをクライアントから受け取り、ユーザーの戦績・所持金を更新している。
    - 対象：PrivateApi/Controller/BattleController.cs、UserController.cs、Service/UserService.cs、frontend

- [ ] モンスター選出処理の無限ループ対策
    - 現状：選出要求数が候補数を超えると、重複回避ループが終了しない。
    - 対象：PrivateApi/Domain/_GameSystem/BattleSystem.cs、Controller/BattleController.cs

- [ ] クローラーの異常終了判定の改善
    - 現状：取得・保存に失敗してもログ出力だけで処理を続け、バッチが正常終了扱いになる場合がある。
    - 対象：batch/goBatch/internal/crawler/service、cmd/guitar、cmd/job

- [ ] Goroutine内のpanic処理の見直し
    - 現状：main()のrecover()では別Goroutineで発生したpanicを捕捉できない。
    - 対象：batch/goBatch/cmd、internal/crawler/service

- [ ] Collector単位での例外処理
    - 現状：Collectorから例外が伝播すると、MetricWorker全体が停止する可能性がある。
    - 対象：Monitor/Worker/MetricWorker.cs、Monitor/Collector

- [ ] メトリクス保存前の容量見積もり・保存期間・削除方針の策定
    - 現状：メトリクスの永続化は未実装であり、保存容量と保持期間の管理を設計する必要がある。
    - 対象：Monitor、PostgreSQL

- [ ] DBバックアップの復元試験・復旧手順の確立
    - 現状：pg_dumpによるバックアップは実装済みだが、復元可能性と復旧手順の定期的な検証状況は不明。
    - 対象：batch/goBatch/internal/dbArchiver、infrastructure/db/backup、_docs/memo.md

- [ ] DB初期化SQLと現行スキーマの差異解消
    - 現状：init.sqlにt_jobs、t_job_features、t_job_options、t_job_features_createdが存在しない。
    - 対象：infrastructure/db/init/init.sql


# 優先度：中
- [ ] スキル更新処理のトランザクション化
    - 現状：複数のスキルを順次更新しており、途中で失敗すると一部だけ更新される。
    - 対象：PrivateApi/Controller/EditController.cs、Service/EditService.cs

- [ ] アイテム購入時の整合性保証
    - 現状：購入可能店舗・販売停止状態などのサーバー側検証が不足している。
    - 対象：PrivateApi/Controller/ShopController.cs、Service/ShopService.cs、Sql/ShopSQL.cs

- [ ] 購入・戦績更新の多重実行対策
    - 現状：二重送信・同時実行時の更新結果を保証する仕組みが十分でない。
    - 対象：PrivateApi/Controller/ShopController.cs、UserController.cs、関連Service・SQL

- [ ] ギターデータのUPSERT処理改善
    - 現状：UPDATEして対象がなければINSERTする方式のため、同時実行時に競合する可能性がある。
    - 対象：batch/goBatch/internal/crawler/repository/guitar.go、repository/sql/guitar.go

- [ ] 案件検索結果と総件数の整合性確保
    - 現状：一覧取得では特徴テーブルをINNER JOINするが、総件数取得では同じJOINがない。
    - 対象：PrivateApi/Sql/JobSQL.cs

- [ ] DB制約の整備
    - 現状：初期化SQLに外部キー制約や業務上必要なCHECK制約が見当たらない。
    - 対象：infrastructure/db/init/init.sql、PostgreSQL

- [ ] 案件データの更新・再収集方針の整備
    - 現状：取得済みURLを除外する方式では、既存案件の条件変更を追跡しにくい。
    - 対象：batch/goBatch/internal/crawler/scraper/job_*.go、repository/job.go

- [ ] HTTP通信のタイムアウト設定
    - 現状：Goクローラーの一部がタイムアウト未設定のhttp.Get()を使用している。
    - 対象：batch/goBatch/internal/crawler/scraper/scraper_core.go、各Scraper

- [ ] HTTPレスポンスのリソース解放
    - 現状：GoのfetchApiData()で非正常レスポンス時にBodyをCloseしていない。
    - 対象：batch/goBatch/internal/crawler/scraper/scraper_core.go

- [ ] Monitor送信結果の検証
    - 現状：PostAsJsonAsync()のHTTPステータスを確認していない。
    - 対象：Monitor/Worker/MetricWorker.cs

- [ ] CancellationTokenの伝播
    - 現状：Monitorの収集・送信処理に停止要求が十分に伝播していない。
    - 対象：Monitor/Worker、Monitor/Collector

- [ ] エラー通知の重複抑制処理改善
    - 現状：例外通知履歴が排他制御されていないListに蓄積され、削除されない。
    - 対象：CSLib/Middleware/ExceptionHandler.cs

- [ ] APIエラーレスポンスの標準化
    - 現状：入力不正や所持金不足など、利用者側のエラーでも500を返す箇所がある。
    - 対象：PrivateApi/Controller、CSLib/Middleware/ExceptionHandler.cs

- [ ] バッチの多重起動防止
    - 現状：前回のバッチが終了していない状態で次回の実行時刻を迎えた場合の制御が見当たらない。
    - 対象：batch/goBatch、batch/AutoBattle、cron設定

- [ ] 案件検索SQLの実行計画分析
    - 現状：複数テーブルのJOIN、EXISTS、GROUP BY、DISTINCT集約を使用している。実行計画と負荷は未測定。
    - 対象：PrivateApi/Sql/JobSQL.cs

- [ ] インデックスの設計・最適化
    - 現状：初期化SQL上では主キー・一意制約以外のインデックスが見当たらない。現行DBの状態は要確認。
    - 対象：infrastructure/db/init/init.sql、PostgreSQL

- [ ] 部分一致検索の最適化
    - 現状：ILIKEによる部分一致検索を使用しており、データ増加時に検索コストが高くなる可能性がある。
    - 対象：PublicApi/Services/GuitarsService.cs、PrivateApi/Service/JobService.cs

- [ ] ページネーションの改善
    - 現状：OFFSET方式のコストに加え、ページ番号の上限によって取得できないデータが生じ得る。
    - 対象：PublicApi/RequestDtos/GuitarsRequest.cs、PrivateApi/Domain/DTO/JobsRequest.cs、各検索SQL

- [ ] ページネーションのソート順安定化
    - 現状：同一価格・同一更新時刻などの場合の並び順が一意に決まらない。
    - 対象：PublicApi/Services/GuitarsService.cs、PrivateApi/Sql/JobSQL.cs

- [ ] Reactの検索API呼び出し回数削減
    - 現状：初期表示や検索条件変更時に複数のuseEffectからAPIを呼び出している。
    - 対象：frontend/src/pages/GuitarGalleryPage.tsx、JobPage.tsx

- [ ] Monitorの収集間隔の個別設定
    - 現状：PostgreSQL、Docker、ホストなどの収集処理が単一周期で直列実行されている。
    - 対象：Monitor/Worker/MetricWorker.cs、Monitor/Collector

- [ ] クローラーのDB保存効率改善
    - 現状：1件ずつSQLを発行する処理が多く、大量データ保存時に効率を改善できる可能性がある。
    - 対象：batch/goBatch/internal/crawler/repository

- [ ] コンテナのリソース制限
    - 現状：クローラーやChromiumがVPSのCPU・メモリを大量に消費する可能性がある。
    - 対象：compose.prod.yaml、batch/goBatch

- [ ] C#のController・Service・RepositoryのDI化
    - 現状：ControllerやServiceが依存オブジェクトを直接生成しており、テスト時の差し替えが難しい。
    - 対象：PublicApi、PrivateApi、CSLib/Database

- [ ] DBコネクションのライフサイクル管理の統一
    - 現状：各ServiceがDB接続オブジェクトを直接作成しており、生成・利用・破棄の責務が統一されていない。
    - 対象：CSLib/Database/PostgreSQL.cs、PublicApi、PrivateApi、Monitor

- [ ] トランザクション管理方式の統一
    - 現状：TransactionScopeと独自のDBトランザクション管理機能が存在し、接続管理と責務が分散している。
    - 対象：CSLib/Database、PrivateApi/Controller、Service

- [ ] Controllerに存在する業務ロジックのServiceへの移動
    - 現状：購入・バトル・ユーザー登録などの業務処理をControllerが直接制御している。
    - 対象：PrivateApi/Controller、Service

- [ ] リクエスト・レスポンス・DBマッピング用DTOの分離
    - 現状：UserDTOなどが複数の用途で使用され、不要な項目の返却や変更影響の拡大が生じ得る。
    - 対象：PrivateApi/Domain/DTO、PublicApi、frontend/src/types

- [ ] Goの案件特徴・オプションを保持するグローバル変数の廃止
    - 現状：案件の付加情報がパッケージレベルのmapに保存され、排他制御や削除処理を必要としている。
    - 対象：batch/goBatch/internal/crawler/repository/job.go、scraper/job_*.go

- [ ] GoクローラーからDBへの直接依存を削減
    - 現状：Scraperがdb.GetInstance()を通じてRepositoryを作成しているため、処理とDB依存が分離されていない。
    - 対象：batch/goBatch/internal/crawler/scraper/job_*.go、service、pkg/db

- [ ] Reactの検索・状態管理ロジックの整理
    - 現状：検索条件、URL反映、ページ変更、通信処理が複数のuseEffectに分散している。
    - 対象：frontend/src/pages/GuitarGalleryPage.tsx、JobPage.tsx、hooks

- [ ] APIのリクエスト・レスポンスの型安全性向上
    - 現状：APIクライアントのリクエスト型にanyがあり、レスポンスの実体と宣言型の一致を保証していない。
    - 対象：frontend/src/lib/apiClient.ts、frontend/src/types

- [ ] メトリクスが途絶えた場合の異常表示
    - 現状：受信停止時に直近の監視値が画面に残り、古い値を正常な値と誤認する可能性がある。
    - 対象：frontend/src/pages/MonitorPage.tsx、components/monitorPage

- [ ] SignalRの接続失敗・再接続失敗時の処理
    - 現状：自動再接続は設定済みだが、初回接続失敗や再接続の終了時の状態表示・復旧処理が不足している。
    - 対象：frontend/src/pages/MonitorPage.tsx

- [ ] Collectorごとの収集成功・失敗状態の管理
    - 現状：収集失敗時に空のメトリクスを返すCollectorがあり、正常な欠測と異常を区別できない。
    - 対象：Monitor/Collector、Monitor/Worker/MetricWorker.cs

- [ ] 停止中のDockerコンテナの検出
    - 現状：稼働中のコンテナを取得し、対象が存在しない場合はメトリクスを返さない。
    - 対象：Monitor/Collector/Docker/DockerEngineClient.cs、ContainerStats.cs

- [ ] 本番環境のディスク使用量監視の実現
    - 現状：本番Composeでホストのディスク容量取得が無効に設定されている。
    - 対象：compose.prod.yaml、Monitor/Collector/Host/Disk.cs

- [ ] 監視値の正確性検証
    - 現状：ライブラリやOSごとの取得値の意味と、実際の監視値の一致を検証する必要がある。
    - 対象：Monitor/Collector、frontend/src/components/monitorPage

- [ ] カウンター型メトリクスの差分・変化率の算出
    - 現状：PostgreSQLのコミット・ロールバックなどを累積値として取得・表示している。
    - 対象：Monitor/Collector/Database/Postgres.cs、frontend/src/components/monitorPage

- [ ] カウンターのリセット・コンテナ再起動への対応
    - 現状：累積値のリセットや監視対象の再起動を考慮した差分計算の仕組みがない。
    - 対象：Monitor、frontend/src/components/monitorPage

- [ ] メトリクス収集処理自体の負荷計測
    - 現状：収集周期は計測しているが、CollectorごとのCPU・メモリ・実行時間は計測していない。
    - 対象：Monitor/Worker/MetricWorker.cs、Monitor/Collector

- [ ] PostgreSQLの監視対象DB名の設定化
    - 現状：監視用SQLのDB名がkaz_appに固定されている。
    - 対象：Monitor/Collector/Database/Postgres.cs

- [ ] 未実装のEventWorkerによる仮イベント送信の停止
    - 現状：未実装を示す仮イベントを毎秒送信している。
    - 対象：Monitor/Worker/EventWorker.cs、Monitor/Program.cs

- [ ] バトル・スキル・状態異常の単体テスト
    - 現状：バトル・スキル・状態異常の業務ロジックに対する自動テストが存在しない。
    - 対象：PrivateApi/Domain/_GameSystem、_Monster、_Factory

- [ ] DBを利用した結合テスト
    - 現状：SQL、トランザクション、DB制約を検証する自動結合テストが存在しない。
    - 対象：CSLib/Database、PublicApi、PrivateApi、batch/goBatch

- [ ] GoクローラーのHTML解析テスト拡充
    - 現状：共通処理などのテストはあるが、サイト別HTML解析の回帰テストが不足している。
    - 対象：batch/goBatch/internal/crawler/scraper

- [ ] TypeScriptの型チェックをビルド工程に追加
    - 現状：npm run buildはViteによるビルドであり、独立したTypeScriptの型チェック工程がない。
    - 対象：frontend/package.json、tsconfig、GitHub Actions

- [ ] Monitorのメトリクス変換・計算処理の単体テスト
    - 現状：単位変換、使用率、差分計算などの変換処理に対する自動テストが存在しない。
    - 対象：Monitor/Collector、frontend/src/components/monitorPage

- [ ] GitHub ActionsによるPR時の自動ビルド・テスト
    - 現状：既存ワークフローはデプロイ用で、PR時の自動品質チェックがない。
    - 対象：.github/workflows、backend、frontend、batch/goBatch

- [ ] APIの負荷試験
    - 現状：同時アクセスや大量検索時の応答時間・リソース消費を評価する負荷試験が整備されていない。
    - 対象：PublicApi、PrivateApi、PostgreSQL、nginx

- [ ] デプロイ時のヘルスチェック強化
    - 現状：デプロイ完了判定が主にコンテナのrunning状態に依存している。
    - 対象：deploy.sh、compose.prod.yaml

- [ ] デプロイ失敗時のロールバック手順の整備
    - 現状：デプロイ失敗時に旧バージョンへ復旧する手順が自動化されていない。
    - 対象：deploy.sh、.github/workflows、Docker

- [ ] バックアップファイルの原子性確保
    - 現状：最終ファイル名で直接バックアップを書き込んでおり、処理中断時に不完全なファイルが残る可能性がある。
    - 対象：batch/goBatch/internal/dbArchiver/service/dbArchiver.go

- [ ] ファイルログの容量上限とローテーションの統一
    - 現状：Dockerログには上限設定があるが、APIやバッチのファイルログには個別の管理方式が存在する。
    - 対象：CSLib/Logging/LoggerConfig.cs、batch/goBatch/pkg/utils、compose.base.yaml

- [ ] 巨大なメソッド・コンポーネントの責務分割
    - 現状：複数の責務を含む長いControllerメソッド・Reactページ・クローラーが存在する。
    - 対象：PrivateApi/Controller、frontend/src/pages、batch/goBatch/internal/crawler

- [ ] TypeScriptのany型の削減
    - 現状：APIクライアントなどでanyを使用しており、型安全性を十分に活用できていない。
    - 対象：frontend/src/lib/apiClient.ts、frontend/src

- [ ] null許容型と実際のnullチェックの整合性確認
    - 現状：取得結果がnullになり得る箇所で、nullチェックなしにプロパティを参照している処理がある。
    - 対象：PrivateApi/Controller/ShopController.cs、関連Service・DTO、frontend

- [ ] Reactの非同期処理の競合対策
    - 現状：検索要求をキャンセル・識別しておらず、古い検索結果が新しい結果を上書きする可能性がある。
    - 対象：frontend/src/pages/GuitarGalleryPage.tsx、JobPage.tsx、lib/apiClient.ts

- [ ] Goのエラー戻り値を無視している箇所の見直し
    - 現状：バッチログ更新や一部のブラウザ操作などでエラーの戻り値を確認していない。
    - 対象：batch/goBatch/cmd、internal/crawler/scraper


# 優先度：低
- [ ] INSERT文へのカラム名明記
    - 現状：カラム名を省略したINSERT文が複数あり、テーブル変更の影響を受けやすい。
    - 対象：PrivateApi/Sql、batch/goBatch/internal/crawler/repository

- [ ] 通信リトライ・バックオフの方針統一
    - 現状：通信先やエラー種別ごとの再試行方針が統一されていない。
    - 対象：Monitor、batch/goBatch、CSLib/Notify

- [ ] マスタデータのキャッシュ導入
    - 現状：メーカー・コード値など更新頻度の低いデータを画面表示時に繰り返し取得している。
    - 対象：PublicApi、PrivateApi、frontend

- [ ] C#のJSON命名規則の統一
    - 現状：PrivateApiではPascalCase、PublicApiとSignalRではcamelCaseを使用している。
    - 対象：PrivateApi/Program.cs、PublicApi/Program.cs、frontend/src/types

- [ ] 案件・ギター検索処理の共通化の検討
    - 現状：検索条件、ページネーション、結果取得など類似する処理が存在する。
    - 対象：PublicApi/Services/GuitarsService.cs、PrivateApi/Service/JobService.cs、frontend

- [ ] DTOの独自Validation処理の整理
    - 現状：DTOのプロパティsetterに独自のValidationが組み込まれており、DBマッピング時にも実行される。
    - 対象：PrivateApi/Domain/DTO、Common/_Filter/Validation.cs

- [ ] メトリクスの時刻管理の統一
    - 現状：Metricの収集時刻はDateTime.Nowを使用しており、保存・配信・表示時の時刻管理方針を整理する余地がある。
    - 対象：Monitor/Domain/Metric.cs、frontend/src/types/Monitor.ts、PostgreSQL

- [ ] メトリクスの集計・ダウンサンプリング
    - 現状：メトリクスの長期保存に対応する集計処理は未実装。
    - 対象：Monitor、PostgreSQL

- [ ] GoのRace Detectorによる並行処理の検証
    - 現状：Goroutineや共有mapを利用しているが、Race Detectorによる検証結果は未確認。
    - 対象：batch/goBatch

- [ ] E2Eテストの環境構築
    - 現状：ブラウザからAPI・DBまでの一連の処理を検証するE2Eテストが整備されていない。
    - 対象：frontend、PublicApi、PrivateApi、PostgreSQL

- [ ] DBバックアップ処理へのポート設定の反映
    - 現状：pg_dump実行時にDB_PORTを使用せず、接続先ポートが既定値に依存している。
    - 対象：batch/goBatch/internal/dbArchiver/service/dbArchiver.go

- [ ] Docker・本番・ローカル設定の重複削減
    - 現状：Compose、Dockerfile、起動設定などに設定が分散しており、環境間の差異を整理する余地がある。
    - 対象：compose.*.yaml、各Dockerfile、nginx、アプリ設定

- [ ] Git管理下のビルド済みDLLなどの整理
    - 現状：batch/AutoBattle/AutoBattle.dllなどのビルド成果物がGit管理されている。
    - 対象：batch/AutoBattle、.gitignore

- [ ] 未使用のCRA由来ファイルの削除
    - 現状：未使用のApp.tsx、App.test.*、setupTests.*、reportWebVitals.*が残っている。
    - 対象：frontend/src

- [ ] 命名規則・スペルミスの修正
    - 現状：FetctEditMonsters、FecthEditSkillsなどのスペルミスや命名の不統一が存在する。
    - 対象：PrivateApi、frontend、batch/goBatch

- [ ] コメントアウトされた不要コードの整理
    - 現状：認証フィルターやテスト用バトル処理などコメントアウトされたコードが残っている。
    - 対象：backend/PrivateApi、frontend/src

- [ ] 環境依存のマジックナンバー・文字列の定数化
    - 現状：処理間隔、固定DB名、固定パスなどの値が各処理に直接記述されている。
    - 対象：backend、batch/goBatch、frontend

- [ ] ソースコードとドキュメントの整合性維持
    - 現状：DBスキーマや実装済み機能など、コードと説明の差異が発生し得る。
    - 対象：README.md、AGENTS.md、_docs/memo.md
