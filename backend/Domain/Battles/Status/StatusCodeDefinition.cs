namespace Domain.Battles.Status;

public sealed record StatusCodeDefinition(
    int StateType, string Name, string ShortName, double CancelRate);
