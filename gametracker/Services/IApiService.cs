using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using GameTracker;

namespace GameTracker.Services;

public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    public ApiService()
    {
        // Для локальной разработки. В продакшене выносите в конфиг
        _httpClient = new HttpClient
        {
            BaseAddress = new Uri("https://localhost:5001/")
        };
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/login", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        catch
        {
            return null;
        }
    }

    public async Task<AuthResponse?> RegisterAsync(RegisterRequest request)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("api/auth/register", request);
            if (!response.IsSuccessStatusCode) return null;
            return await response.Content.ReadFromJsonAsync<AuthResponse>();
        }
        catch
        {
            return null;
        }
    }
}