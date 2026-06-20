using LocalLlmChat.Chat;
using LocalLlmChat.Configuration;
using LocalLlmChat.ConsoleUi;
using LocalLlmChat.ModelLoading;
using LocalLlmChat.Prompts;

// Thin composition root. Resolve configuration, wire up the collaborators, run.
// All chat logic lives in the Chat/ and ConsoleUi/ folders.

ChatOptions options = ChatOptionsFactory.Create(args);

var app = new ConsoleChatApp(
    options,
    new GgufModelValidator(),
    new LlamaChatEngineFactory(),
    new TemplateSystemPromptProvider(Environment.GetEnvironmentVariable("LLM_SYSTEM_PROMPT")));

// Allow Ctrl+C to end the session cleanly.
using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    return await app.RunAsync(cts.Token);
}
catch (OperationCanceledException)
{
    return 0;
}
catch (Exception ex)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.Error.WriteLine($"Fatal error: {ex.Message}");
    Console.ResetColor();
    return 1;
}
