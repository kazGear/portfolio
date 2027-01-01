using Repository.Batch;

namespace WebApi.Private.Services
{
    public class BatchLogger(BatchLogRepository repository)
    {
        public Task<BatchConfigRow> InsertStartLog(string batchName)
            => repository.InsertStartLog(batchName);

        public Task UpdateError(Exception ex, BatchConfigRow config)
            => repository.UpdateStatus(config.LogId, "ERROR", $"{ex.Message}\n{ex.StackTrace}");

        public Task UpdateStatus(BatchConfigRow config, TimeSpan timeSpan)
        {
            string status;
            if (config.TimeoutMinutes < timeSpan.TotalMinutes)
            {
                status = "TIMEOUT";
            }
            else if (config.ExpectedDurationMinutes < timeSpan.TotalMinutes)
            {
                status = "SLOW";
            }
            else
            {
                status = "SUCCESS";
            }

            return repository.UpdateStatus(config.LogId, status, string.Empty);
        }
    }
}
