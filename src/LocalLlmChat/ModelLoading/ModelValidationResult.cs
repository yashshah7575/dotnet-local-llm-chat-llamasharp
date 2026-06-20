namespace LocalLlmChat.ModelLoading;

/// <summary>
/// Outcome of validating a configured model path before attempting to load it.
/// </summary>
public sealed record ModelValidationResult(bool IsValid, string Message)
{
    public static ModelValidationResult Valid(string path) =>
        new(true, $"Model file found: {path}");

    public static ModelValidationResult Invalid(string message) =>
        new(false, message);
}
