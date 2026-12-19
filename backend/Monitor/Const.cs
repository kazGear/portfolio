namespace Monitor
{
    public static class Category
    {
        public const string CPU = "cpu";
        public const string MEMORY = "memory";
        public const string DISK = "disk";
        public const string SWAP = "swap";
        public const string NETWORK = "network";
        public const string PROCESS = "process";
        public const string NGINX = "nginx";
        public const string DOTNET = "dotnet";
        public const string DATABASE = "database";
        public const string DOCKER = "docker";
    }
    
    public static class MetricType
    {
        /// <summary>
        /// 特定の瞬間の計測値
        /// </summary>
        public const string GAUGE = "gauge";

        /// <summary>
        /// 累積値
        /// </summary>
        public const string COUNTER = "counter";
    }

    public static class Severity
    {
        public const string INFO = "info";
        public const string WARNING = "warning";
        public const string CRITICAL = "critical";
    }

    public static class Unit
    {
        public const string COUNT = "count";
        public const string PERCENT = "%";

        // Data size
        public const string BYTE = "B";

        // Time
        public const string SECOND = "s";

        // Frequency
        public const string HERTZ = "Hz";
        public const string KILOHERTZ = "kHz";
        public const string MEGAHERTZ = "MHz";
        public const string GIGAHERTZ = "GHz";
    }

    internal static class LinuxCpuStat
    {
        // /proc/stat の cpu 行を空白で分割した後の位置。
        public const int LABEL_INDEX = 0;
        public const int USER_TICKS_INDEX = 1;

        // user から steal までの項目数。guest と guest_nice は合計に含めない。
        public const int TOTAL_TICK_FIELD_COUNT = 8;
        public const int REQUIRED_FIELD_COUNT = USER_TICKS_INDEX + TOTAL_TICK_FIELD_COUNT;
    }

    internal static class LinuxProcessStat
    {
        // /proc/<PID>/stat から PID とプロセス名を除き、state を先頭にした配列の位置。
        public const int PARENT_PID_INDEX = 1;
        public const int USER_CPU_TICKS_INDEX = 11;
        public const int SYSTEM_CPU_TICKS_INDEX = 12;
        public const int START_TIME_TICKS_INDEX = 19;
        public const int RESIDENT_PAGE_COUNT_INDEX = 21;
        public const int REQUIRED_FIELD_COUNT = RESIDENT_PAGE_COUNT_INDEX + 1;
    }

    public static class MetricName
    {
        /// <summary>
        /// 対象リソースの総容量を表す指標名
        /// </summary>
        public const string TOTAL_SIZE = "total_size";
        /// <summary>
        /// 受信したデータ量を表す指標名
        /// </summary>
        public const string RECEIVE = "receive";
        /// <summary>
        /// 送信したデータ量を表す指標名
        /// </summary>
        public const string SENT = "sent";
        /// <summary>
        /// CPUの論理コアごとの使用率を表す指標名
        /// </summary>
        public const string CPU_CORE_USAGE = "cpu_core_usage";
        /// <summary>
        /// メモリまたはディスクの空き容量を表す指標名
        /// </summary>
        public const string FREE_SIZE = "free_size";
        /// <summary>
        /// メモリとスワップの使用率を表す指標名
        /// </summary>
        public const string USAGE_RATE = "usage_rate";
        /// <summary>
        /// ディスクの空き率を表す指標名
        /// </summary>
        public const string FREE_RATE = "free_rate";
        /// <summary>
        /// ディスク読み込み速度をByte/秒で表す指標名
        /// </summary>
        public const string DISK_READ_BYTES_PER_SECOND = "disk_read_bytes_per_second";
        /// <summary>
        /// ディスク書き込み速度をByte/秒で表す指標名
        /// </summary>
        public const string DISK_WRITE_BYTES_PER_SECOND = "disk_write_bytes_per_second";
        /// <summary>
        /// ディスク読み込み操作数を回/秒で表す指標名
        /// </summary>
        public const string DISK_READ_OPERATIONS_PER_SECOND = "disk_read_operations_per_second";
        /// <summary>
        /// ディスク書き込み操作数を回/秒で表す指標名
        /// </summary>
        public const string DISK_WRITE_OPERATIONS_PER_SECOND = "disk_write_operations_per_second";
        /// <summary>
        /// ディスクの読み込み待ちキュー長を表す指標名
        /// </summary>
        public const string DISK_READ_QUEUE_LENGTH = "disk_read_queue_length";
        /// <summary>
        /// ディスクの書き込み待ちキュー長を表す指標名
        /// </summary>
        public const string DISK_WRITE_QUEUE_LENGTH = "disk_write_queue_length";
        /// <summary>
        /// ネットワークの受信パケット数をパケット/秒で表す指標名
        /// </summary>
        public const string RECEIVED_PACKETS_PER_SECOND = "received_packets_per_second";
        /// <summary>
        /// ネットワークの送信パケット数をパケット/秒で表す指標名
        /// </summary>
        public const string SENT_PACKETS_PER_SECOND = "sent_packets_per_second";
        /// <summary>
        /// GCヒープのサイズを表す指標名
        /// </summary>
        public const string HEAP_SIZE = "heap_size";
        /// <summary>
        /// GCヒープ内で断片化している領域のサイズを表す指標名
        /// </summary>
        public const string FRAGMENTED_SIZE = "fragmented_size";
        /// <summary>
        /// GCヒープ用にコミットされたメモリの総量を表す指標名
        /// </summary>
        public const string TOTAL_COMMITED_SIZE = "total_committed_size";
        /// <summary>
        /// Nginxが現在処理中のアクティブ接続数を表す指標名
        /// </summary>
        public const string ACTIVE_CONNECTIONS = "active_connections";
        /// <summary>
        /// Nginx起動後に受け付けた接続の累積数を表す指標名
        /// </summary>
        public const string ACCEPTED_CONNECTIONS = "accepted_connections";
        /// <summary>
        /// Nginx起動後に処理した接続の累積数を表す指標名
        /// </summary>
        public const string HANDLED_CONNECTIONS = "handled_connections";
        /// <summary>
        /// Nginx起動後に処理したリクエストの累積数を表す指標名
        /// </summary>
        public const string REQUESTS = "requests";
        /// <summary>
        /// Nginxがリクエストヘッダーを読み込んでいる接続数を表す指標名
        /// </summary>
        public const string READING_CONNECTIONS = "reading_connections";
        /// <summary>
        /// Nginxがクライアントへ応答を書き込んでいる接続数を表す指標名
        /// </summary>
        public const string WRITING_CONNECTIONS = "writing_connections";
        /// <summary>
        /// Nginxが次のリクエストを待っているkeep-alive接続数を表す指標名
        /// </summary>
        public const string WAITING_CONNECTIONS = "waiting_connections";
        /// <summary>
        /// 一時停止した時間の累積値を表す指標名
        /// </summary>
        public const string TOTAL_PAUSE_TIME = "total_pause_time";
        /// <summary>
        /// .NETスレッドプールに現在存在するスレッド数を表す指標名
        /// </summary>
        public const string THREAD_POOL_THREAD_COUNT = "thread_pool_thread_count";
        /// <summary>
        /// スレッドプールのキューに入っていて、まだ実行されていない作業項目数
        /// </summary>
        public const string THREAD_POOL_PENDING_WORK_ITEM_COUNT = "thread_pool_pending_work_item_count";
        /// <summary>
        /// スレッドプールが完了させた作業項目の累積数
        /// </summary>
        public const string THREAD_POOL_COMPLETED_WORK_ITEM_COUNT = "thread_pool_completed_work_item_count";
        /// <summary>
        /// プロセス開始後にMonitorロックの取得で競合した累積回数を表す指標名
        /// </summary>
        public const string LOCK_CONTENTION_COUNT = "lock_contention_count";
        /// <summary>
        /// 発生したガベージコレクションの累積回数. 0 は短命オブジェクトが中心
        /// </summary>
        public const string GENERATION_0_COLLECTION_COUNT = "generation_0_collection_count";
        /// <summary>
        /// 発生したガベージコレクションの累積回数. 1 は中間世代
        /// </summary>
        public const string GENERATION_1_COLLECTION_COUNT = "generation_1_collection_count";
        /// <summary>
        /// 発生したガベージコレクションの累積回数. 2 は長期間生存するオブジェクト
        /// </summary>
        public const string GENERATION_2_COLLECTION_COUNT = "generation_2_collection_count";
        /// <summary>
        /// PostgreSQLでコミットされたトランザクションの累積数を表す指標名
        /// </summary>
        public const string TRANSACTIONS_COMMITTED = "transactions_committed";
        /// <summary>
        /// PostgreSQLでロールバックされたトランザクションの累積数を表す指標名
        /// </summary>
        public const string TRANSACTIONS_ROLLED_BACK = "transactions_rolled_back";
        /// <summary>
        /// PostgreSQLの共有バッファで読み込み要求がヒットした割合を表す指標名
        /// </summary>
        public const string CACHE_HIT_RATE = "cache_hit_rate";
        /// <summary>
        /// PostgreSQLのクエリが一時ファイルへ書き込んだデータ量の累積値を表す指標名
        /// </summary>
        public const string TEMPORARY_BYTES = "temporary_bytes";
        /// <summary>
        /// PostgreSQLで検出されたデッドロックの累積数を表す指標名
        /// </summary>
        public const string DEADLOCKS = "deadlocks";
        /// <summary>
        /// DockerコンテナのCPU使用率を表す指標名
        /// </summary>
        public const string DOCKER_CPU_USAGE = "docker_cpu_usage";
        /// <summary>
        /// Dockerコンテナのキャッシュを除いたメモリ使用量を表す指標名
        /// </summary>
        public const string DOCKER_MEMORY_USAGE = "docker_memory_usage";
        /// <summary>
        /// Dockerコンテナに設定されたメモリ上限を表す指標名
        /// </summary>
        public const string DOCKER_MEMORY_LIMIT = "docker_memory_limit";
        /// <summary>
        /// Dockerコンテナのメモリ使用率を表す指標名
        /// </summary>
        public const string DOCKER_MEMORY_USAGE_RATE = "docker_memory_usage_percent";
        /// <summary>
        /// Dockerコンテナが受信したネットワークデータ量の累積値を表す指標名
        /// </summary>
        public const string DOCKER_NETWORK_RECEIVED = "docker_network_received";
        /// <summary>
        /// Dockerコンテナが送信したネットワークデータ量の累積値を表す指標名
        /// </summary>
        public const string DOCKER_NETWORK_SENT = "docker_network_sent";
        /// <summary>
        /// Dockerコンテナがブロックデバイスから読み込んだデータ量を表す指標名
        /// </summary>
        public const string DOCKER_BLOCK_READ = "docker_block_read";
        /// <summary>
        /// Dockerコンテナがブロックデバイスへ書き込んだデータ量を表す指標名
        /// </summary>
        public const string DOCKER_BLOCK_WRITE = "docker_block_write";
        /// <summary>
        /// Dockerコンテナ内のプロセス数を表す指標名
        /// </summary>
        public const string DOCKER_PID_COUNT = "docker_pid_count";
    }

    public static class EventName
    {
    }
}
