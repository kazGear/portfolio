namespace Domain.Battles.Status;

public sealed record StatusCodeSetup(
    int StateType, string Name, string ShortName, double CancelRate);
