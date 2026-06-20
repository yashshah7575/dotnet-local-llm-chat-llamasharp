namespace LocalLlmChat.Configuration;

/// <summary>
/// Strongly typed settings for a local LLM chat session. Every value has a safe
/// default so the app degrades gracefully when nothing is configured.
/// </summary>
public sealed class ChatOptions
{
    /// <summary>
    /// Absolute or relative path to a local GGUF model file.
    /// Model files are large and are intentionally NOT committed to the repo.
    /// </summary>
    public string ModelPath { get; init; } = "models/model.gguf";

    /// <summary>Maximum context window (in tokens) the model keeps in memory.</summary>
    public uint ContextSize { get; init; } = 2048;

    /// <summary>
    /// Number of model layers to offload to the GPU.
    /// Set to 0 for CPU-only (the default and the most portable choice).
    /// Increase it when running with a CUDA or Metal backend and enough VRAM.
    /// </summary>
    public int GpuLayerCount { get; init; } = 0;

    /// <summary>Maximum number of tokens to generate per assistant reply.</summary>
    public int MaxTokens { get; init; } = 256;

    /// <summary>
    /// Strings that, when produced by the model, stop generation. This prevents
    /// the model from continuing the conversation on the user's behalf.
    /// </summary>
    public IReadOnlyList<string> AntiPrompts { get; init; } = new[] { "User:" };

    /// <summary>Sampling temperature; higher is more creative, lower is more focused.</summary>
    public float Temperature { get; init; } = 0.7f;
}
