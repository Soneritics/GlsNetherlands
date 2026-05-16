namespace GlsNetherlands.Endpoints;

internal class ProductionEndpoints : IEndpointsFactory
{
    public static string BaseUrl { get; } = "https://api.gls.nl/v1/api/";
}