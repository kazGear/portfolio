using CSLib.Database;
using Monitor.Domain;

namespace Monitor.Collector.Database
{
    public class Postgres : IMetricCollector
    {
        private readonly IDatabase _db;

        private readonly string _sqlPgStatDatabase =
            @"
                SELECT
                       xact_commit AS XactCommit,
                       xact_rollback AS XactRollback,
                       COALESCE(100.0 * blks_hit / NULLIF(blks_hit + blks_read, 0), 0) AS CacheHitRate,
                       temp_bytes AS TempBytes,
                       deadlocks AS Deadlocks
                  FROM
                       pg_stat_database
                 WHERE
                       datname = 'kaz_app';";

        public Postgres(IDatabase db)
        {
            _db = db;
        }

        public async Task<IList<Metric>> CollectAsync()
        {
            try
            {
                IEnumerable<PostgresDto> dtos = await _db.Select<PostgresDto>(_sqlPgStatDatabase);
                var dto = dtos.First();

                return new List<Metric>()
                {
                    Commited(dto),
                    Rollback(dto),
                    CacheHitRate(dto),
                    TempBytes(dto),
                    Deadlocks(dto),
                };
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                return [];
            }
        }

        private Metric Commited(PostgresDto dto)
        {
            return new Metric()
            {
                Category = Category.DATABASE,
                MetricName = MetricName.TRANSACTIONS_COMMITTED,
                MetricType = MetricType.COUNTER,
                Value = dto.XactCommit,
                Unit = Unit.COUNT,
            };
        }

        private Metric Rollback(PostgresDto dto)
        {
            return new Metric()
            {
                Category = Category.DATABASE,
                MetricName = MetricName.TRANSACTIONS_ROLLED_BACK,
                MetricType = MetricType.COUNTER,
                Value = dto.XactRollback,
                Unit = Unit.COUNT,
            };
        }

        private Metric CacheHitRate(PostgresDto dto)
        {
            return new Metric()
            {
                Category = Category.DATABASE,
                MetricName = MetricName.CACHE_HIT_RATE,
                MetricType = MetricType.GAUGE,
                Value = (double)dto.CacheHitRate,
                Unit = Unit.PERCENT,
            };
        }

        private Metric TempBytes(PostgresDto dto)
        {
            return new Metric()
            {
                Category = Category.DATABASE,
                MetricName = MetricName.TEMPORARY_BYTES,
                MetricType = MetricType.COUNTER,
                Value = dto.TempBytes,
                Unit = Unit.BYTE,
            };
        }

        private Metric Deadlocks(PostgresDto dto)
        {
            return new Metric()
            {
                Category = Category.DATABASE,
                MetricName = MetricName.DEADLOCKS,
                MetricType = MetricType.COUNTER,
                Value = dto.Deadlocks,
                Unit = Unit.COUNT,
            };
        }
    }
}
