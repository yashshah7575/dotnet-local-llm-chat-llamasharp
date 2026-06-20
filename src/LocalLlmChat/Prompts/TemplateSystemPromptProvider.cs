namespace LocalLlmChat.Prompts;

/// <summary>
/// Provides a configurable system-prompt template. Pass a custom prompt to the
/// constructor, or fall back to a safe, generic assistant persona.
///
/// Do NOT bake private, confidential, or personal information into prompts that
/// you commit to source control.
/// </summary>
public sealed class TemplateSystemPromptProvider : ISystemPromptProvider
{
    private const string DefaultPrompt =
        "You are a helpful, concise, and honest AI assistant running locally on " +
        "the user's machine. Answer questions clearly. If you are unsure, say so " +
        "rather than inventing an answer.";

    private readonly string _prompt;

    public TemplateSystemPromptProvider(string? prompt = null)
    {
        _prompt = string.IsNullOrWhiteSpace(prompt) ? DefaultPrompt : prompt!.Trim();
    }

    public string GetSystemPrompt() => _prompt;
}
