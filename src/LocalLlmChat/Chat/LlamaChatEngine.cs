using LLama;
using LLama.Common;

namespace LocalLlmChat.Chat;

/// <summary>
/// LLamaSharp-backed chat engine. Owns the native model weights, context, and
/// the running <see cref="ChatSession"/>, and disposes them deterministically.
/// </summary>
public sealed class LlamaChatEngine : IChatEngine
{
    private readonly LLamaWeights _weights;
    private readonly LLamaContext _context;
    private readonly ChatSession _session;
    private readonly InferenceParams _inferenceParams;

    internal LlamaChatEngine(
        LLamaWeights weights,
        LLamaContext context,
        ChatSession session,
        InferenceParams inferenceParams)
    {
        _weights = weights;
        _context = context;
        _session = session;
        _inferenceParams = inferenceParams;
    }

    public async IAsyncEnumerable<string> ChatAsync(
        string userMessage,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var message = new ChatHistory.Message(AuthorRole.User, userMessage);

        await foreach (string token in _session.ChatAsync(message, _inferenceParams, cancellationToken))
        {
            yield return token;
        }
    }

    public void Dispose()
    {
        _context.Dispose();
        _weights.Dispose();
    }
}
