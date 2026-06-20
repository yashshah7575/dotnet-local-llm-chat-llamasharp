using LocalLlmChat.Configuration;

namespace LocalLlmChat.ModelLoading;

/// <summary>
/// Validates that a model is present and usable before the app tries to load it,
/// so users get a friendly message instead of a native crash.
/// </summary>
public interface IModelValidator
{
    ModelValidationResult Validate(ChatOptions options);
}
