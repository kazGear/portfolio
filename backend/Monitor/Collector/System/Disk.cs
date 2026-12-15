using Monitor.Domain;
using PerformanceStatistics;

namespace Monitor.Collector.System
{
    public class Disk : IMetricCollector
    {
        private readonly IPerformanceStatistics _stats;

        public Disk(IPerformanceStatistics stats)
        {
            _stats = stats;
        }

        public Task<IList<Metric>> CollectAsync()
        {
            IList<Metric> metrics = new List<Metric>();
            AddMetrics(metrics);
            AddVolumeMetrics(metrics);

            return Task.FromResult(metrics);
        }

        private void AddMetrics(IList<Metric> metrics)
        {
            CommonFuncs.AddMetric(metrics, Usage());
            CommonFuncs.AddMetric(metrics, TotalSize());
            CommonFuncs.AddMetric(metrics, FreeSize());
            CommonFuncs.AddMetric(metrics, FreeRate());
            CommonFuncs.AddMetric(metrics, ReadBytesPerMillisecond());
            CommonFuncs.AddMetric(metrics, WriteBytesPerMillisecond());
            CommonFuncs.AddMetric(metrics, ReadOperationsPerMillisecond());
            CommonFuncs.AddMetric(metrics, WriteOperationsPerMillisecond());
        }

        private void AddVolumeMetrics(IList<Metric> metrics)
        {
            foreach (var volume in _stats.System.Volumes)
            {
                metrics.Add(VolumeUsage(volume));
                metrics.Add(VolumeTotalSize(volume));
            }
        }

        private Metric? Usage()
        {
            var value = _stats.System.TotalDiskUsedMegabytes;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = value.Value * 1024d * 1024d,
                Unit = Unit.BYTE,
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

        private Metric? ReadBytesPerMillisecond()
        {
            var value = _stats.System.TotalDiskReadBytesPerSecond;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_READ_BYTES_PER_MILLISECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value / 1000d,
                Unit = Unit.BYTE + "/" + Unit.MILLISECOND,
            };
        }

        private Metric? WriteBytesPerMillisecond()
        {
            var value = _stats.System.TotalDiskWriteBytesPerSecond;
 
            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_WRITE_BYTES_PER_MILLISECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value / 1000d,
                Unit = Unit.BYTE + "/" + Unit.MILLISECOND,
            };
        }

        private Metric? ReadOperationsPerMillisecond()
        {
            var value = _stats.System.TotalDiskReadOperations;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_READ_OPERATIONS_PER_MILLISECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value / 1000d,
                Unit = Unit.COUNT + "/" + Unit.MILLISECOND,
            };
        }

        private Metric? WriteOperationsPerMillisecond()
        {
            var value = _stats.System.TotalDiskWriteOperations;

            if (!value.HasValue) return null;

            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.DISK_WRITE_OPERATIONS_PER_MILLISECOND,
                MetricType = MetricType.GAUGE,
                Value = value.Value / 1000d,
                Unit = Unit.COUNT + "/" + Unit.MILLISECOND,
            };
        }

        private Metric VolumeUsage(VolumeInfo volume)
        {
            return new Metric()
            {
                Category = Category.DISK,
                MetricName = MetricName.USAGE,
                MetricType = MetricType.GAUGE,
                Value = volume.UsedBytes,
                Unit = Unit.BYTE,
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