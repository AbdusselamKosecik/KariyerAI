namespace KariyerAI.Application.Lookups;

public record LookupDto(
    Guid Id,
    string Name);

public record ProvinceLookupDto(
    int Id,
    string Name);

public record DistrictLookupDto(
    int Id,
    string Name,
    int ProvinceId);
