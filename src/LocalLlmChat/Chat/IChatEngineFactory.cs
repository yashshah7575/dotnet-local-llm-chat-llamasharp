using LocalLlmChat.Configuration;

namespace LocalLlmChat.Chat;

/// <summary>
/// Creates a ready-to-use <see cref="IChatEngine"/> by loading the model and
/// seeding the system prompt. Abstracted so the console UI never references
/// LLamaSharp directly (Dependency Inversion Principle).
/// </summary>
public interface IChatEngineFactory
{
    IChatEngine Create(ChatOptions options, string systemPrompt);
}
