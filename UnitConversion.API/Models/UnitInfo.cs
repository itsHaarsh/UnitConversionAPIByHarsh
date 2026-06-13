namespace UnitConversion.API.Models;

public record UnitInfo(string Key, string Name, string Symbol);

public record CategoryInfo(string Key, string Name, IReadOnlyList<UnitInfo> Units);
