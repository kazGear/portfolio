using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.Host
{
    public class Disk : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;
        private readonly bool _diskSpaceEnabled;

        public Disk(IPerformanceStatistics stats, IConfiguration configuration)
        {
            _stats = stats;
            _diskSpaceEnabled = configuration.GetValue<bool>("Monitor:Host:DiskSpaceEnabled");
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>();
            AddMetrics(metrics);
            if (_diskSpaceEnabled) AddVolumeMetrics(metrics);

            return Task.FromResult(metrics);
        }

        private void AddMetrics(IList<Metric> metrics)
        {
            if (_diskSpaceEnabled)
            {
                CommonFuncs.AddMetric(metrics, UsageRate());
                CommonFuncs.AddMetric(metrics, TotalSize());
                CommonFuncs.AddMetric(metrics, FreeSize());
                CommonFuncs.AddMetric(metrics, FreeRate());
            }

            CommonFuncs.AddMetric(metrics, ReadBytesPerSecond());
            CommonFuncs.AddMetric(metrics, WriteBytesPerSecond());
            CommonFuncs.AddMetric(metrics, ReadOperationsPerSecond());
            CommonFuncs.AddMetric(metrics, WriteOperationsPerSecond());
        }

        private void AddVolumeMetrics(IList<Metric> metrics)
        {
            foreach (var volume in _stats.System.Volumes)
            {
                CommonFuncs.AddMetric(metrics, VolumeUsageRate(volume));
                metrics.Add(VolumeTotalSize(volume));
            }
        }

        private Metric? UsageRate()
        {
            var used = _stats.System.TotalDiskUsedMegabytes;
            var total = _stats.System.TotalDiskSizeMegabytes;

            if (!used.HasValue || !total.HasValue || total.Value <= 0) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.USAGE_RATE,
                MetricType = MetricType.GAUGE,
                Value = used.Value / total.Value * 100,
                Unit = Unit.PERCENT,
            };
        }

        private Metric? TotalSize()
        {
            var value = _stats.System.TotalDiskSizeMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? FreeSize()
        {
            var value = _stats.System.TotalDiskFreeMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.FREE_SIZE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
            };
        }

        private Metric? FreeRate()
        {
            var value = _stats.System.TotalDiskFreePercent;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.FREE_RATE,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.PERCENT,
            };
        }

        private Metric? ReadBytesPerSecond()
        {
            var value = _stats.System.TotalDiskReadBytesPerSecond;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_READ_BYTES_PER_SECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        private Metric? WriteBytesPerSecond()
        {
            var value = _stats.System.TotalDiskWriteBytesPerSecond;
 
            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_WRITE_BYTES_PER_SECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.BYTE + "/" + Unit.SECOND,
            };
        }

        private Metric? ReadOperationsPerSecond()
        {
            var value = _stats.System.TotalDiskReadOperations;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_READ_OPERATIONS_PER_SECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.COUNT + "/" + Unit.SECOND,
            };
        }

        private Metric? WriteOperationsPerSecond()
        {
            var value = _stats.System.TotalDiskWriteOperations;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_WRITE_OPERATIONS_PER_SECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value,
                Unit = Unit.COUNT + "/" + Unit.SECOND,
            };
        }

        private Metric? VolumeUsageRate(VolumeInfo volume)
        {
            if (volume.TotalBytes <= 0) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.USAGE_RATE,
                MetricType = MetricType.GAUGE,
                Value = (double)volume.UsedBytes / volume.TotalBytes * 100,
                Unit = Unit.PERCENT,
                InstanceId = volume.Name,
            };
        }

        private Metric VolumeTotalSize(VolumeInfo volume)
        {
            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.TOTAL_SIZE,
                MetricType = MetricType.GAUGE,
                Value = volume.TotalBytes,
                Unit = Unit.BYTE,
                InstanceId = volume.Name,
            };
        }
    }
}
