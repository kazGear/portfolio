using CSLib.Database;
using Repository.Batch.Sql;

namespace Repository.Batch;

public sealed class BatchLogRepository(IDatabase database)
{
    public async Task<BatchConfigRow> InsertStartLog(string batchName)
    {
        var parameters = new { batch_name = batchName };

        await database.Execute(BatchLogSQL.InsertStartLog(), parameters);
        IEnumerable<BatchConfigRow> configs =
            await database.Select<BatchConfigRow>(BatchLogSQL.GetConfig(), parameters);

        return configs.Single();
    }

    public Task UpdateStatus(long logId, string status, string message)
    {
        var parameters = new { log_id = logId, status, message };

        return database.Execute(BatchLogSQL.UpdateStatus(), parameters);
    }
}
