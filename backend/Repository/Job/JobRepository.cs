using CSLib.Const;
using CSLib.Database;
using Dapper;
using Repository.Job.Sql;
using System.Text;

namespace Repository.Job;

public sealed class JobRepository(IDatabase database)
{
    public async Task<(IEnumerable<JobRow> Jobs, int TotalCount)> SelectJobs(JobSearch req)
    {
        // SQL パーツ構築
        string conditions        = CreateConditions(req);
        string featureConditions = CreateFeatureConditions(req);

        DynamicParameters param = CreateParams(req);

        // 案件情報取得
        IEnumerable<JobRow> jobs =
            await database.Select<JobRow>(
                JobSQL.SelectJobs(conditions, featureConditions), param);

        // 検索総件数
        int totalCount =
            (await database.Select<int>(
                JobSQL.GetTotalCount(conditions, featureConditions), param)).First();

        return (jobs, totalCount);
    }

    private DynamicParameters CreateParams(JobSearch req)
    {
        var param = new DynamicParameters();

        param.Add("title", $"%{req.Title}%");
        param.Add("location", req.Location);
        param.Add("min_salary_at_month_specified_min", req.MinSalaryAtMonthSpecifiedMin);
        param.Add("min_salary_at_month_specified_max", req.MinSalaryAtMonthSpecifiedMax);
        param.Add("max_salary_at_month_specified_min", req.MaxSalaryAtMonthSpecifiedMin);
        param.Add("max_salary_at_month_specified_max", req.MaxSalaryAtMonthSpecifiedMax);
        param.Add("Work_place", req.WorkPlace);
        param.Add("source_site", req.SourceSite);
        param.Add("page", req.Page);
        param.Add("page_size", req.PageSize);
        param.Add("is_hide_old_job", req.IsHideOldJob);

        int id = 0;
        foreach (string feature in req.FeatureNames)
        {
            param.Add($"feature_{id}", feature);
            id ++;
        }
        return param;
    }

    private string CreateConditions(JobSearch req)
    {
        StringBuilder conditions = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(req.Title))
        {
            conditions.AppendLine("AND title iLIKE @title");
        }
        if (!string.IsNullOrWhiteSpace(req.Location))
        {
            conditions.AppendLine($"AND location = @location");
        }
        if (!string.IsNullOrWhiteSpace(req.MinSalaryAtMonthSpecifiedMin))
        {
            conditions.AppendLine("AND min_salary_at_month >= @min_salary_at_month_specified_min::int");
        }
        if (!string.IsNullOrWhiteSpace(req.MinSalaryAtMonthSpecifiedMax))
        {
            conditions.AppendLine("AND min_salary_at_month <= @min_salary_at_month_specified_max::int");
        }
        if (!string.IsNullOrWhiteSpace(req.MaxSalaryAtMonthSpecifiedMin))
        {
            conditions.AppendLine("AND max_salary_at_month >= @max_salary_at_month_specified_min::int");
        }
        if (!string.IsNullOrWhiteSpace(req.MaxSalaryAtMonthSpecifiedMax))
        {
            conditions.AppendLine("AND max_salary_at_month <= @max_salary_at_month_specified_max::int");
        }
        if (!string.IsNullOrWhiteSpace(req.WorkPlace))
        {
            conditions.AppendLine($"AND work_place = @work_place");
        }
        if (!string.IsNullOrWhiteSpace(req.SourceSite))
        {
            conditions.AppendLine($"AND source_site = @source_site");
        }
        if (req.IsHideOldJob)
        {
            // 掲載するのは更新日（取得日）から○○ヵ月以内の案件
            conditions.AppendLine($"AND updated_at >= NOW() - INTERVAL '{Const.RECENCY_THRESHOLD}'");
        }
        return conditions.ToString();
    }

    private string CreateFeatureConditions(JobSearch req)
    {
        StringBuilder conditions = new StringBuilder();

        int id = 0;
        foreach (string feature in req.FeatureNames)
        {
            string SQL = @$"
                AND EXISTS
                    (
                       SELECT 1
                         FROM t_job_features AS f
                        WHERE id             = f.job_id
                          AND f.feature_name = @feature_{id}
                    )
            ";
            conditions.AppendLine(SQL);
            id ++;
        }

        return conditions.ToString();
    }

    public async Task<IEnumerable<string>> GetFeatures(string category)
    {
        var param = new DynamicParameters();
        param.Add("category", category);

        IEnumerable<string> features =
            await database.Select<string>(JobSQL.GetFeatures(), param);
        
        return features;
    }

    public async Task<IEnumerable<ProjectUsageByFeatureRow>> GetProjectUsageByFeature(string category)
    {
        var param = new DynamicParameters();
        param.Add("category", category);

        IEnumerable<ProjectUsageByFeatureRow> features =
            await database.Select<ProjectUsageByFeatureRow>(JobSQL.SelectProjectUsageByFeature(), param);

        return features;
    }

    public async Task<IEnumerable<WorkPlaceByPrefectureRow>> GetWorkPlaceByPrefecture()
    {
        IEnumerable<WorkPlaceByPrefectureRow> workPlaces =
            await database.Select<WorkPlaceByPrefectureRow>(JobSQL.SelectWorkPlaceByPrefecture());

        return workPlaces;
    }

    public async Task<IEnumerable<SalaryRangeByFeatureRow>> GetSalaryRangeByFeature(string category)
    {
        var param = new DynamicParameters();
        param.Add("category", category);

        IEnumerable<SalaryRangeByFeatureRow> salaries =
            await database.Select<SalaryRangeByFeatureRow>(JobSQL.SelectSalaryRangeByFeature(), param);

        return salaries;
    }

    public async Task<IEnumerable<SavedJobDataStatusRow>> GetSavedJobDataStatus()
    {
        IEnumerable<SavedJobDataStatusRow> status =
            await database.Select<SavedJobDataStatusRow>(JobSQL.SelectSavedJobDataStatus());

        return status;
    }
}
