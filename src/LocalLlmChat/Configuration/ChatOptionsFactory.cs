using System.Globalization;

namespace LocalLlmChat.Configuration;

/// <summary>
/// Builds <see cref="ChatOptions"/> from (in priority order) a command-line
/// model path argument, then environment variables, then built-in defaults.
/// Keeping this resolution logic in one place makes it easy to unit test.
/// </summary>
public static class ChatOptionsFactory
{
    public const string ModelPathEnv = "LLM_MODEL_PATH";
    public const string ContextSizeEnv = "LLM_CONTEXT_SIZE";
    public const string GpuLayersEnv = "LLM_GPU_LAYERS";
    public const string MaxTokensEnv = "LLM_MAX_TOKENS";

    /// <summary>
    /// Resolves options. <paramref name="environment"/> is injectable so tests do
    /// not depend on the real process environment.
    /// </summary>
    public static ChatOptions Create(
        string[]? args = null,
        IReadOnlyDictionary<string, string?>? environment = null)
    {
        string? Env(string key) =>
            environment is not null
                ? (environment.TryGetValue(key, out var v) ? v : null)
                : Environment.GetEnvironmentVariable(key);

        string? modelPath =
            (args is { Length: > 0 } ? args[0] : null)
            ?? Env(ModelPathEnv);

        var defaults = new ChatOptions();

        return new ChatOptions
        {
            ModelPath = string.IsNullOrWhiteSpace(modelPath) ? defaults.ModelPath : modelPath,
            ContextSize = ParseUInt(Env(ContextSizeEnv), defaults.ContextSize),
            GpuLayerCount = ParseInt(Env(GpuLayersEnv), defaults.GpuLayerCount),
            MaxTokens = ParseInt(Env(MaxTokensEnv), defaults.MaxTokens),
        };
    }

    private static uint ParseUInt(string? value, uint fallback) =>
        uint.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : fallback;

    private static int ParseInt(string? value, int fallback) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsed)
            ? parsed
            : fallback;
}
