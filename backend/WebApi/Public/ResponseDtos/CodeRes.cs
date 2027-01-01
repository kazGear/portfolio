using Repository.Guitar;

﻿namespace WebApi.Public.ResponseDtos
{
    public record CodeRes
    {
        public string Category { get; init; } = string.Empty;

        public int Code { get; init; }

        public string Name { get; init; } = string.Empty;

        internal static CodeRes FromRow(GuitarCodeRow row) => new()
        {
            Category = row.Category,
            Code = row.Code,
            Name = row.Name
        };
    }
}
