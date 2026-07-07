using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Nestora.Web.Models;

namespace Nestora.Web.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public ApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
    }

    private T? HandleHttpError<T>(HttpResponseMessage response, string defaultMessage)
    {
        string message = defaultMessage;
        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
            message = "Unauthorized. Please login again.";
        else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
            message = "Access denied. Only owners can perform this action.";
        else if (response.StatusCode == System.Net.HttpStatusCode.InternalServerError)
            message = "Internal server error. Please try again later.";

        if (typeof(T).IsGenericType && typeof(T).GetGenericTypeDefinition() == typeof(ApiResponseModel<>))
        {
            var errorResponse = Activator.CreateInstance<T>();
            typeof(T).GetProperty("IsSuccess")?.SetValue(errorResponse, false);
            typeof(T).GetProperty("Message")?.SetValue(errorResponse, message);
            return errorResponse;
        }
        return default;
    }

    private T? ProcessResponse<T>(HttpResponseMessage response, string content)
    {
        if (response.IsSuccessStatusCode)
        {
            if (string.IsNullOrWhiteSpace(content))
                return default;

            try
            {
                return JsonSerializer.Deserialize<T>(content, _jsonOptions);
            }
            catch
            {
                return HandleHttpError<T>(response, "Failed to parse API response.");
            }
        }
        else
        {
            if (!string.IsNullOrWhiteSpace(content) && content.TrimStart().StartsWith("{"))
            {
                try
                {
                    return JsonSerializer.Deserialize<T>(content, _jsonOptions);
                }
                catch
                {
                    // Fallback to HTTP status mapping if deserialization fails
                }
            }

            return HandleHttpError<T>(response, $"Request failed with status code {response.StatusCode}.");
        }
    }

    public async Task<T?> GetAsync<T>(string endpoint, string? token = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            return ProcessResponse<T>(response, content);
        }
        catch (Exception ex)
        {
            return HandleHttpError<T>(new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError), $"Connection error: {ex.Message}");
        }
    }

    public async Task<T?> PostAsync<T>(string endpoint, object data, string? token = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Content = new StringContent(
                JsonSerializer.Serialize(data, _jsonOptions), Encoding.UTF8, "application/json");

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            return ProcessResponse<T>(response, content);
        }
        catch (Exception ex)
        {
            return HandleHttpError<T>(new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError), $"Connection error: {ex.Message}");
        }
    }

    public async Task<T?> PutAsync<T>(string endpoint, object data, string? token = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Put, endpoint);
            request.Content = new StringContent(
                JsonSerializer.Serialize(data, _jsonOptions), Encoding.UTF8, "application/json");

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            return ProcessResponse<T>(response, content);
        }
        catch (Exception ex)
        {
            return HandleHttpError<T>(new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError), $"Connection error: {ex.Message}");
        }
    }

    public async Task<T?> PostFormAsync<T>(string endpoint, MultipartFormDataContent content, string? token = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Post, endpoint);
            request.Content = content;

            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var responseContent = await response.Content.ReadAsStringAsync();
            return ProcessResponse<T>(response, responseContent);
        }
        catch (Exception ex)
        {
            return HandleHttpError<T>(new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError), $"Connection error: {ex.Message}");
        }
    }

    public async Task<T?> DeleteAsync<T>(string endpoint, string? token = null)
    {
        try
        {
            var request = new HttpRequestMessage(HttpMethod.Delete, endpoint);
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var response = await _httpClient.SendAsync(request);
            var content = await response.Content.ReadAsStringAsync();
            return ProcessResponse<T>(response, content);
        }
        catch (Exception ex)
        {
            return HandleHttpError<T>(new HttpResponseMessage(System.Net.HttpStatusCode.InternalServerError), $"Connection error: {ex.Message}");
        }
    }
}
