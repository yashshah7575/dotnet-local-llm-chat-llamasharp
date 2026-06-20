using LocalLlmChat.Configuration;

namespace LocalLlmChat.ModelLoading;

/// <summary>
/// Verifies that the configured GGUF model path exists and looks like a model
/// file. This is pure file-system logic with no native dependency, so it is
/// fully unit-testable.
/// </summary>
public sealed class GgufModelValidator : IModelValidator
{
    private const string GgufExtension = ".gguf";

    private readonly Func<string, bool> _fileExists;

    public GgufModelValidator() : this(File.Exists)
    {
    }

    // Constructor used by tests to inject a fake file-system check.
    public GgufModelValidator(Func<string, bool> fileExists)
    {
        _fileExists = fileExists ?? throw new ArgumentNullException(nameof(fileExists));
    }

    public ModelValidationResult Validate(ChatOptions options)
    {
        ArgumentNullException.ThrowIfNull(options);

        if (string.IsNullOrWhiteSpace(options.ModelPath))
        {
            return ModelValidationResult.Invalid(
                "No model path configured. Set LLM_MODEL_PATH or pass the path as the first argument.");
        }

        if (!options.ModelPath.EndsWith(GgufExtension, StringComparison.OrdinalIgnoreCase))
        {
            return ModelValidationResult.Invalid(
                $"Model path '{options.ModelPath}' does not look like a GGUF file (expected a '{GgufExtension}' extension).");
        }

        if (!_fileExists(options.ModelPath))
        {
            return ModelValidationResult.Invalid(
                $"Model file not found at '{options.ModelPath}'.\n" +
                "Download a public GGUF model first (see the README) and point LLM_MODEL_PATH at it.");
        }

        return ModelValidationResult.Valid(options.ModelPath);
    }
}
