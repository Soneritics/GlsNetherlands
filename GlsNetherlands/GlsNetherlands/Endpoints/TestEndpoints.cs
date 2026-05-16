namespace GlsNetherlands.Endpoints;

internal class TestEndpoints : IEndpointsFactory
{
    public static string BaseUrl { get; } = "https://api.gls.nl/test/v1/api/";
}