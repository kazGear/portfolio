using Repository.Guitar;

﻿namespace PublicApi.ResponseDtos
{
    public record CodeResponse
    {
        public string Category { get; init; } = string.Empty;

        public int Code { get; init; }

        public string Name { get; init; } = string.Empty;

        internal static CodeResponse FromRow(GuitarCodeRow row) => new()
        {
            Category = row.Category,
            Code = row.Code,
            Name = row.Name
        };
    }
}
