namespace UnitConversion.API.Models;

public record ConversionResult(
    string Category,
    string FromUnit,
    string ToUnit,
    double InputValue,
    double OutputValue,
    string Formula
);
