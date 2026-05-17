using System.Net;
using System.Net.Http.Headers;
using GlsNetherlands.Exceptions;
using GlsNetherlands.Models;
using GlsNetherlands.Models.Responses;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace GlsNetherlands.Services;

public abstract class ServiceBase(string username, string password, HttpClient httpClient)
{
    protected string Username { get; } = username;
    protected string Password { get; } = password;
    private HttpClient HttpClient { get; } = httpClient;

    public Dictionary<string, List<string>>? LastErrors { get; protected set; }

    public HttpStatusCode? LastRequestStatus { get; protected set; }
    
    private readonly JsonSerializerSettings _serializerSettings = new ()
    {
        ContractResolver = new DefaultContractResolver
        {
            NamingStrategy = new CamelCaseNamingStrategy()
        },
        NullValueHandling = NullValueHandling.Ignore
    };
    
    protected async Task<TResult> GetApiResult<TResult>(HttpMethod httpMethod, string endPoint, object? post = null)
    {
        var request = await GetHttpRequestMessage(httpMethod, endPoint, post);
        var apiResult = await HttpClient.SendAsync(request);
        LastRequestStatus = apiResult.StatusCode;
        return await GetProcessedResult<TResult>(apiResult);
    }
    
    protected async Task CallApi(HttpMethod httpMethod, string endPoint, object? post = null)
    {
        var request = await GetHttpRequestMessage(httpMethod, endPoint, post);
        var apiResult = await HttpClient.SendAsync(request);

        LastRequestStatus = apiResult.StatusCode;
    }

    private async Task<HttpRequestMessage> GetHttpRequestMessage(HttpMethod httpMethod, string endpoint, object? post = null)
    {
        return await Task.Run(() =>
        {
            var result = new HttpRequestMessage(httpMethod, endpoint);
            result.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            if (post != null)
            {
                var serialized = JsonConvert.SerializeObject(post, _serializerSettings);
                result.Content = new StringContent(serialized);
                result.Content.Headers.ContentType = new MediaTypeHeaderValue("application/json");
            }

            return result;
        });
    }

    private async Task<TResult> GetProcessedResult<TResult>(HttpResponseMessage httpResponseMessage)
    {
        if (!httpResponseMessage.IsSuccessStatusCode)
            throw await GetHttpException(httpResponseMessage);

        return await GetDeserializedResponse<TResult>(httpResponseMessage)
               ?? throw new NotFoundException();
    }

    private async Task<Exception> GetHttpException(HttpResponseMessage httpResponseMessage)
    {
        // First set the error message so it can be retrieved
        LastErrors = (await GetDeserializedResponse<ApiResponseObject>(httpResponseMessage))?.Errors;

        // Throw specific exceptions for some headers.
        switch (httpResponseMessage.StatusCode)
        {
            case HttpStatusCode.Unauthorized:
                return new UnauthorizedException();

            case HttpStatusCode.TooManyRequests:
                return new TooManyRequestsException();

            // For every other unsuccessful HTTP code, throw an HttpRequestException
            default:
                try
                {
                    httpResponseMessage.EnsureSuccessStatusCode();
                }
                catch (Exception e)
                {
                    return e;
                }
                break;
        }

        // This should not happen
        return new Exception($"HttpRequestException occurred with message '{LastErrors?.FirstOrDefault().Key ?? "Unknown error"}'");
    }

    private async Task<TResult?> GetDeserializedResponse<TResult>(HttpResponseMessage httpResponseMessage)
    {
        var msgString = await httpResponseMessage.Content.ReadAsStringAsync();

        try
        {
            return JsonConvert.DeserializeObject<TResult>(msgString);
        }
        catch
        {
            return default;
        }
    }
}