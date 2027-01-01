namespace Repository.Guitar
{
    public record GuitarCodeRow
    {
        public string Category { get; init; } = string.Empty;

        public int Code { get; init; }

        public string Name { get; init; } = string.Empty;
    }
}
