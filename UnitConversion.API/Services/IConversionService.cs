// Harsh: keeping this minimal — just what the controller needs to call into the service.
// If we ever add more endpoints (history, favourites, etc.) they'll all go through here.

using UnitConversion.API.Models;

namespace UnitConversion.API.Services;

public interface IConversionService
{
    IReadOnlyList<CategoryInfo> GetCategories();
    ConversionResult Convert(ConversionRequest request);
}
