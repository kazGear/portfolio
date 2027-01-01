namespace Repository.Job;

public sealed record JobSearch(
    string? Title,
    string? Location,
    string? MinSalaryAtMonthSpecifiedMin,
    string? MinSalaryAtMonthSpecifiedMax,
    string? MaxSalaryAtMonthSpecifiedMin,
    string? MaxSalaryAtMonthSpecifiedMax,
    string? WorkPlace,
    string? SourceSite,
    IEnumerable<string> FeatureNames,
    int Page,
    int PageSize,
    bool IsHideOldJob);
