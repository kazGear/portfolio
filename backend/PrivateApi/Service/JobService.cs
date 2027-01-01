using Repository.Job;
using PrivateApi.Domain.DTO;

namespace PrivateApi.Service
{
    public class JobService
    {
        private readonly JobRepository _repository;

        public JobService(JobRepository repository)
        {
            _repository = repository;
        }

        public async Task<JobsResponse> GetJobs(JobsRequest req)
        {
            var search = new JobSearch(
                req.Title,
                req.Location,
                req.MinSalaryAtMonthSpecifiedMin,
                req.MinSalaryAtMonthSpecifiedMax,
                req.MaxSalaryAtMonthSpecifiedMin,
                req.MaxSalaryAtMonthSpecifiedMax,
                req.WorkPlace,
                req.SourceSite,
                req.FeatureNames!,
                req.Page,
                req.PageSize,
                req.IsHideOldJob);
            var (jobs, totalCount) = await _repository.SelectJobs(search);

            // csvを分離する
            SplitFeatures(jobs);
            SplitOptions(jobs);

            JobsResponse res = new JobsResponse()
            {
                TotalCount = totalCount,
                Page       = req.Page,
                PageSize   = req.PageSize,
                TotalPages = (int)Math.Ceiling((decimal)totalCount / (decimal)req.PageSize),
                HasPrev    = req.Page > 1,
                HasNext    = req.Page * req.PageSize < totalCount,
                Jobs       = jobs,
            };
            return res;
        }

        private void SplitFeatures(IEnumerable<JobRow> jobs)
        {
            foreach (JobRow job in jobs)
            {
                IEnumerable<string> featuresNames = job.FeatureNamesCSV.Split(",");
                job.FeatureNames = featuresNames;
            }
        }

        private void SplitOptions(IEnumerable<JobRow> jobs)
        {
            foreach (JobRow job in jobs)
            {
                IEnumerable<string> options = job.OptionsCSV.Split(",");
                job.Options = options;
            }
        }

        public Task<IEnumerable<string>> GetFeatures(string category)
            => _repository.GetFeatures(category);

        public Task<IEnumerable<ProjectUsageByFeatureRow>> GetProjectUsageByFeature(string category)
            => _repository.GetProjectUsageByFeature(category);

        public async Task<IEnumerable<WorkPlaceByPrefectureRow>> GetWorkPlaceByPrefecture()
        {
            IEnumerable<WorkPlaceByPrefectureRow> workPlaces =
                await _repository.GetWorkPlaceByPrefecture();

            foreach (WorkPlaceByPrefectureRow dto in workPlaces)
            {   
                // 所在地不明に対してラベル付け
                if (string.IsNullOrWhiteSpace(dto.Location)) dto.Location = "？？？";
            }
            return workPlaces;
        }

        public async Task<IEnumerable<SalaryRangeByFeatureRow>> GetSalaryRangeByFeature(string category)
        {
            IEnumerable<SalaryRangeByFeatureRow> salaries =
                await _repository.GetSalaryRangeByFeature(category);

            foreach (SalaryRangeByFeatureRow dto in salaries)
            {
                // 小数点以下切り捨て
                dto.SalaryLower  = Math.Truncate(dto.SalaryLower);
                dto.SalaryMedian = Math.Truncate(dto.SalaryMedian);
                dto.SalaryHigher = Math.Truncate(dto.SalaryHigher);
            }
            return salaries;
        }

        public Task<IEnumerable<SavedJobDataStatusRow>> GetSavedJobDataStatus()
            => _repository.GetSavedJobDataStatus();
    }
}
