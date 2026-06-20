namespace LocalLlmChat.Chat;

/// <summary>
/// A stateful chat engine: it remembers conversation history and streams the
/// assistant's reply token-by-token. Disposing releases the native model.
/// </summary>
public interface IChatEngine : IDisposable
{
    /// <summary>
    /// Sends a user message and asynchronously streams the assistant's response.
    /// </summary>
    IAsyncEnumerable<string> ChatAsync(string userMessage, CancellationToken cancellationToken = default);
}
