namespace KariyerAI.Domain.Interfaces;

public interface IAiService
{
    Task<string> SendPromptAsync(string systemPrompt, string userPrompt);
}
