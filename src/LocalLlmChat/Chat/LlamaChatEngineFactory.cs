using LLama;
using LLama.Common;
using LLama.Sampling;
using LocalLlmChat.Configuration;

namespace LocalLlmChat.Chat;

/// <summary>
/// Loads a local GGUF model with LLamaSharp and wires up an interactive chat
/// session. All hardware tuning (context size, GPU offload, sampling) is driven
/// by <see cref="ChatOptions"/> so nothing is hard-coded.
/// </summary>
public sealed class LlamaChatEngineFactory : IChatEngineFactory
{
    public IChatEngine Create(ChatOptions options, string systemPrompt)
    {
        ArgumentNullException.ThrowIfNull(options);
        ArgumentException.ThrowIfNullOrWhiteSpace(systemPrompt);

        var parameters = new ModelParams(options.ModelPath)
        {
            ContextSize = options.ContextSize,
            // GpuLayerCount = 0 keeps everything on the CPU (most portable).
            // Raise it with a CUDA/Metal backend to offload work to the GPU.
            GpuLayerCount = options.GpuLayerCount,
        };

        LLamaWeights weights = LLamaWeights.LoadFromFile(parameters);
        LLamaContext context = weights.CreateContext(parameters);
        var executor = new InteractiveExecutor(context);

        var history = new ChatHistory();
        history.AddMessage(AuthorRole.System, systemPrompt);

        var session = new ChatSession(executor, history);

        var inferenceParams = new InferenceParams
        {
            MaxTokens = options.MaxTokens,
            AntiPrompts = options.AntiPrompts.ToList(),
            SamplingPipeline = new DefaultSamplingPipeline
            {
                Temperature = options.Temperature,
            },
        };

        return new LlamaChatEngine(weights, context, session, inferenceParams);
    }
}
