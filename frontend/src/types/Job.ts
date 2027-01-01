export interface JobsResponse {
    totalCount: number;
    page:       number;
    pageSize:   number;
    totalPages: number;
    hasPrev:    boolean;
    hasNext:    boolean;
    jobs:       Job[];
}

export interface Job {
    id:               number;
    url:              string;
    title:            string;
    location:         string;
    minSalaryAtMonth: number;
    maxSalaryAtMonth: number;
    employmentType:   string;
    workPlace:        string;
    sourceSite:       string;
    createdAt:        string;
    updatedAt:        string;
    featureNamesCSV:  string;
    optionsCSV:       string;
    featureNames:     string[];
    options:          string[];
}

export type JobParams = {
    title:        string;
    location:     string;
    workPlace:    string;
    minSalaryAtMonthSpecifiedMin?: number;
    minSalaryAtMonthSpecifiedMax?: number;
    maxSalaryAtMonthSpecifiedMin?: number;
    maxSalaryAtMonthSpecifiedMax?: number;
    sourceSite:   string;
    featureNames: string[];
    options:      string[];
    page:         number;
    pageSize:     number;
    isHideOldJob: boolean;

    setTitle:        React.Dispatch<React.SetStateAction<string>>;
    setLocation:     React.Dispatch<React.SetStateAction<string>>;
    setWorkPlace:    React.Dispatch<React.SetStateAction<string>>;
    setMinSalaryAtMonthSpecifiedMin: React.Dispatch<React.SetStateAction<number | undefined>>;
    setMinSalaryAtMonthSpecifiedMax: React.Dispatch<React.SetStateAction<number | undefined>>;
    setMaxSalaryAtMonthSpecifiedMin: React.Dispatch<React.SetStateAction<number | undefined>>;
    setMaxSalaryAtMonthSpecifiedMax: React.Dispatch<React.SetStateAction<number | undefined>>;
    setSourceSite:   React.Dispatch<React.SetStateAction<string>>;
    setFeatureNames: React.Dispatch<React.SetStateAction<string[]>>;
    setOptions:      React.Dispatch<React.SetStateAction<string[]>>;
    setPage:         React.Dispatch<React.SetStateAction<number>>;
    setPageSize:     React.Dispatch<React.SetStateAction<number>>;
    setIsHideOldJob: React.Dispatch<React.SetStateAction<boolean>>;
};

export type ProjectUsage = {
    featureName:  string;
    featureCount: number;
    ratio:        number;
}

export type WorkPlace = {
    location:   string;
    fullRemote: number;
    hybrid:     number;
    onSite:     number;
}

export type SalaryRange = {
    featureName:  string;
    salaryLower:  number;
    salaryMedian: number;
    salaryHigher: number;
}

export type SavedJobData = {
    sourceSite:     string;
    savedPageIdMin: number;
    savedPageIdMax: number;
    jobCount:       number;
    existRatio:     number;
}