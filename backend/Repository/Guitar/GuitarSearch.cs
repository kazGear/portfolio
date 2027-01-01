namespace Repository.Guitar;

public sealed record GuitarSearch(
    int? MakerCd,
    string? Name,
    string? Series,
    int? ColorCd,
    string? Color,
    int? BodyMaterialTopCd,
    int? BodyMaterialBackCd,
    int? MinPrice,
    int? MaxPrice,
    string Order,
    string? Sort,
    int Page,
    int PageSize);
