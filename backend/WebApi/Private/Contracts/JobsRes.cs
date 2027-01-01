using Repository.Job;
namespace WebApi.Private.Contracts
{
    public record JobsRes
    {
        public int TotalCount { get; init; }

        public int Page { get; init; }

        public int PageSize { get; init; }

        public int TotalPages { get; init; }

        public bool HasPrev { get; init; }

        public bool HasNext { get; init; }

        public IEnumerable<JobRow> Jobs { get; init; } = [];
    }
}
