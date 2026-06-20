using LocalLlmChat.Chat;
using LocalLlmChat.Configuration;
using LocalLlmChat.ModelLoading;
using LocalLlmChat.Prompts;

namespace LocalLlmChat.ConsoleUi;

/// <summary>
/// Drives the interactive console experience: validate the model, load it, then
/// run a read-evaluate-print chat loop until the user quits. Holds no LLamaSharp
/// references itself — it talks only to abstractions.
/// </summary>
public sealed class ConsoleChatApp
{
    private const string ExitCommand = "exit";

    private readonly ChatOptions _options;
    private readonly IModelValidator _validator;
    private readonly IChatEngineFactory _engineFactory;
    private readonly ISystemPromptProvider _promptProvider;

    public ConsoleChatApp(
        ChatOptions options,
        IModelValidator validator,
        IChatEngineFactory engineFactory,
        ISystemPromptProvider promptProvider)
    {
        _options = options ?? throw new ArgumentNullException(nameof(options));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _engineFactory = engineFactory ?? throw new ArgumentNullException(nameof(engineFactory));
        _promptProvider = promptProvider ?? throw new ArgumentNullException(nameof(promptProvider));
    }

    /// <summary>Returns a process exit code (0 = success).</summary>
    public async Task<int> RunAsync(CancellationToken cancellationToken = default)
    {
        ModelValidationResult validation = _validator.Validate(_options);
        if (!validation.IsValid)
        {
            WriteLine(ConsoleColor.Yellow, validation.Message);
            return 1;
        }

        WriteLine(ConsoleColor.DarkGray,
            $"Loading model: {_options.ModelPath} (context={_options.ContextSize}, gpuLayers={_options.GpuLayerCount})");

        using IChatEngine engine = _engineFactory.Create(_options, _promptProvider.GetSystemPrompt());

        WriteLine(ConsoleColor.DarkGray, "Model loaded. Type your message, or 'exit' to quit.\n");

        await RunChatLoopAsync(engine, cancellationToken);

        WriteLine(ConsoleColor.DarkGray, "\nGoodbye.");
        return 0;
    }

    private async Task RunChatLoopAsync(IChatEngine engine, CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            Write(ConsoleColor.Green, "You: ");
            string? input = Console.ReadLine();

            if (input is null || input.Trim().Equals(ExitCommand, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            if (string.IsNullOrWhiteSpace(input))
            {
                continue;
            }

            Write(ConsoleColor.Cyan, "Assistant: ");
            await foreach (string token in engine.ChatAsync(input, cancellationToken))
            {
                Console.Write(token);
            }

            Console.WriteLine();
        }
    }

    private static void Write(ConsoleColor color, string text)
    {
        Console.ForegroundColor = color;
        Console.Write(text);
        Console.ResetColor();
    }

    private static void WriteLine(ConsoleColor color, string text)
    {
        Console.ForegroundColor = color;
        Console.WriteLine(text);
        Console.ResetColor();
    }
}
