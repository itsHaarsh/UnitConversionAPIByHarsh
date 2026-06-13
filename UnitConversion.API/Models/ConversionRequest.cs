namespace UnitConversion.API.Models;

public record ConversionRequest(string Category, string FromUnit, string ToUnit, double Value);
