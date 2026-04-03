namespace KariyerAI.Infrastructure.AI;

public class CerebrasOptions
{
    public string ApiKey { get; set; } = default!;
    public string BaseUrl { get; set; } = "https://api.cerebras.ai";
    public string Model { get; set; } = "gpt-oss-120b";
}
