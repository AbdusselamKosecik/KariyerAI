using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using KariyerAI.Domain.Interfaces;
using Microsoft.Extensions.Options;

namespace KariyerAI.Infrastructure.AI;

public class CerebrasService : IAiService
{
    private readonly HttpClient _httpClient;
    private readonly CerebrasOptions _options;

    public CerebrasService(HttpClient httpClient, IOptions<CerebrasOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;

        _httpClient.BaseAddress = new Uri(_options.BaseUrl);
        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", _options.ApiKey);
    }

    public async Task<string> SendPromptAsync(string systemMessage, string userMessage)
    {
        var requestBody = new
        {
            model = _options.Model,
            stream = false,
            messages = new[]
            {
                new { role = "system", content = systemMessage },
                new { role = "user", content = userMessage }
            },
            temperature = 0,
            max_tokens = -1,
            seed = 0,
            top_p = 1
        };

        var json = JsonSerializer.Serialize(requestBody);
        var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await _httpClient.PostAsync("/v1/chat/completions", content);
        response.EnsureSuccessStatusCode();

        var responseJson = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(responseJson);
        var root = document.RootElement;

        var choices = root.GetProperty("choices");
        var firstChoice = choices[0];
        var message = firstChoice.GetProperty("message");
        var resultContent = message.GetProperty("content").GetString();

        return resultContent ?? string.Empty;
    }
}
