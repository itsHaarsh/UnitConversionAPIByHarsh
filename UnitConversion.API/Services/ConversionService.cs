using UnitConversion.API.Models;

namespace UnitConversion.API.Services;

// Harsh: core conversion logic lives here.
// Design choice: every unit stores a factor relative to a single base unit per category.
// So converting A → B is just: value * factorA / factorB. Dead simple, easy to extend.
// Temperature is the only exception — offset formulas can't be expressed as a factor,
// so it gets its own method. Took me a minute to remember that from uni lol.

public class ConversionService : IConversionService
{
    // Harsh: hardcoded for now — requirements say hundreds of units in the future,
    // so this should eventually move to a DB + admin panel. For now this is fine.
    private static readonly Dictionary<string, (string Name, Dictionary<string, (string Symbol, string Name, double Factor)> Units)> _categories = new()
    {
        ["length"] = ("Length", new()
        {
            ["meter"]        = ("m",   "Meter",         1.0),
            ["kilometer"]    = ("km",  "Kilometer",     1000.0),
            ["centimeter"]   = ("cm",  "Centimeter",    0.01),
            ["millimeter"]   = ("mm",  "Millimeter",    0.001),
            ["mile"]         = ("mi",  "Mile",          1609.344),
            ["yard"]         = ("yd",  "Yard",          0.9144),
            ["foot"]         = ("ft",  "Foot",          0.3048),
            ["inch"]         = ("in",  "Inch",          0.0254),
            ["nauticalMile"] = ("nmi", "Nautical Mile", 1852.0),   // useful for anyone doing geography/shipping
        }),

        ["weight"] = ("Weight / Mass", new()
        {
            ["kilogram"]  = ("kg", "Kilogram",   1.0),
            ["gram"]      = ("g",  "Gram",       0.001),
            ["milligram"] = ("mg", "Milligram",  0.000001),
            ["metricTon"] = ("t",  "Metric Ton", 1000.0),
            ["pound"]     = ("lb", "Pound",      0.45359237),
            ["ounce"]     = ("oz", "Ounce",      0.02834952),
            ["stone"]     = ("st", "Stone",      6.35029318),      // British unit, but people still use it
        }),

        // Harsh: temperature has no factor — handled separately in ConvertTemperature()
        ["temperature"] = ("Temperature", new()
        {
            ["celsius"]    = ("°C", "Celsius",    0),
            ["fahrenheit"] = ("°F", "Fahrenheit", 0),
            ["kelvin"]     = ("K",  "Kelvin",     0),
        }),

        ["area"] = ("Area", new()
        {
            ["squareMeter"]      = ("m²",  "Square Meter",      1.0),
            ["squareKilometer"]  = ("km²", "Square Kilometer",  1_000_000.0),
            ["squareCentimeter"] = ("cm²", "Square Centimeter", 0.0001),
            ["squareMile"]       = ("mi²", "Square Mile",       2_589_988.11),
            ["squareFoot"]       = ("ft²", "Square Foot",       0.092903),
            ["squareInch"]       = ("in²", "Square Inch",       0.00064516),
            ["acre"]             = ("ac",  "Acre",              4046.8564),
            ["hectare"]          = ("ha",  "Hectare",           10_000.0),
        }),

        ["volume"] = ("Volume", new()
        {
            ["liter"]      = ("L",     "Liter",        1.0),
            ["milliliter"] = ("mL",    "Milliliter",   0.001),
            ["cubicMeter"] = ("m³",    "Cubic Meter",  1000.0),
            ["gallon"]     = ("gal",   "Gallon (US)",  3.785411784),
            ["quart"]      = ("qt",    "Quart (US)",   0.946352946),
            ["pint"]       = ("pt",    "Pint (US)",    0.473176473),
            ["cup"]        = ("cup",   "Cup (US)",     0.2365882365),
            ["fluidOunce"] = ("fl oz", "Fluid Ounce",  0.0295735296),
        }),

        ["speed"] = ("Speed", new()
        {
            ["meterPerSecond"]   = ("m/s",  "Meter/Second",   1.0),
            ["kilometerPerHour"] = ("km/h", "Kilometer/Hour", 0.277778),
            ["milePerHour"]      = ("mph",  "Mile/Hour",      0.44704),
            ["knot"]             = ("kn",   "Knot",           0.514444),
            ["footPerSecond"]    = ("ft/s", "Foot/Second",    0.3048),
        }),

        // Harsh: data storage uses binary (1024) not decimal (1000) — important distinction
        ["data"] = ("Data Storage", new()
        {
            ["byte"]     = ("B",  "Byte",     1.0),
            ["kilobyte"] = ("KB", "Kilobyte", 1024.0),
            ["megabyte"] = ("MB", "Megabyte", 1_048_576.0),
            ["gigabyte"] = ("GB", "Gigabyte", 1_073_741_824.0),
            ["terabyte"] = ("TB", "Terabyte", 1_099_511_627_776.0),
        }),
    };

    public IReadOnlyList<CategoryInfo> GetCategories() =>
        _categories.Select(c => new CategoryInfo(
            c.Key,
            c.Value.Name,
            c.Value.Units.Select(u => new UnitInfo(u.Key, u.Value.Name, u.Value.Symbol)).ToList()
        )).ToList();

    public ConversionResult Convert(ConversionRequest req)
    {
        var category = req.Category.ToLower();

        if (!_categories.TryGetValue(category, out var cat))
            throw new ArgumentException($"Unknown category: {req.Category}");

        if (!cat.Units.TryGetValue(req.FromUnit, out var from))
            throw new ArgumentException($"Unknown unit: {req.FromUnit}");

        if (!cat.Units.TryGetValue(req.ToUnit, out var to))
            throw new ArgumentException($"Unknown unit: {req.ToUnit}");

        double result;
        string formula;

        if (category == "temperature")
        {
            (result, formula) = ConvertTemperature(req.Value, req.FromUnit, req.ToUnit);
        }
        else
        {
            // value → base unit → target unit
            var baseValue = req.Value * from.Factor;
            result = baseValue / to.Factor;
            formula = $"{req.Value} {from.Symbol} × {from.Factor} ÷ {to.Factor} = {result} {to.Symbol}";
        }

        return new ConversionResult(
            cat.Name,
            $"{from.Name} ({from.Symbol})",
            $"{to.Name} ({to.Symbol})",
            req.Value,
            Math.Round(result, 10),
            formula
        );
    }

    // Harsh: always forget the exact formulas — keeping them explicit here
    // so anyone can read it without having to Google "celsius to kelvin formula"
    private static (double Result, string Formula) ConvertTemperature(double value, string from, string to)
    {
        if (from == to) return (value, $"{value} = {value}");

        double celsius = from switch
        {
            "celsius"    => value,
            "fahrenheit" => (value - 32) * 5 / 9,
            "kelvin"     => value - 273.15,
            _ => throw new ArgumentException("Unknown temperature unit")
        };

        double result = to switch
        {
            "celsius"    => celsius,
            "fahrenheit" => celsius * 9 / 5 + 32,
            "kelvin"     => celsius + 273.15,
            _ => throw new ArgumentException("Unknown temperature unit")
        };

        string formula = (from, to) switch
        {
            ("celsius",    "fahrenheit") => $"({value}°C × 9/5) + 32 = {result}°F",
            ("celsius",    "kelvin")     => $"{value}°C + 273.15 = {result}K",
            ("fahrenheit", "celsius")    => $"({value}°F − 32) × 5/9 = {result}°C",
            ("fahrenheit", "kelvin")     => $"({value}°F − 32) × 5/9 + 273.15 = {result}K",
            ("kelvin",     "celsius")    => $"{value}K − 273.15 = {result}°C",
            ("kelvin",     "fahrenheit") => $"({value}K − 273.15) × 9/5 + 32 = {result}°F",
            _ => $"{value} = {result}"
        };

        return (Math.Round(result, 10), formula);
    }
}
