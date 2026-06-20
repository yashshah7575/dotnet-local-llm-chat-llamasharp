namespace LocalLlmChat.Prompts;

/// <summary>
/// Supplies the system prompt that frames the assistant's behaviour.
/// Implementations may load from a file, config, or a built-in template.
/// </summary>
public interface ISystemPromptProvider
{
    string GetSystemPrompt();
}
