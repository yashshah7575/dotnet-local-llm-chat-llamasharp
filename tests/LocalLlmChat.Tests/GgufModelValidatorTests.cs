using LocalLlmChat.Configuration;
using LocalLlmChat.ModelLoading;

namespace LocalLlmChat.Tests;

public class GgufModelValidatorTests
{
    [Fact]
    public void Validate_Fails_WhenPathIsEmpty()
    {
        var validator = new GgufModelValidator(_ => true);

        ModelValidationResult result = validator.Validate(new ChatOptions { ModelPath = "" });

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_Fails_WhenExtensionIsNotGguf()
    {
        var validator = new GgufModelValidator(_ => true);

        ModelValidationResult result = validator.Validate(new ChatOptions { ModelPath = "model.bin" });

        Assert.False(result.IsValid);
        Assert.Contains("GGUF", result.Message);
    }

    [Fact]
    public void Validate_Fails_WhenFileMissing()
    {
        var validator = new GgufModelValidator(_ => false);

        ModelValidationResult result = validator.Validate(new ChatOptions { ModelPath = "models/phi.gguf" });

        Assert.False(result.IsValid);
        Assert.Contains("not found", result.Message);
    }

    [Fact]
    public void Validate_Succeeds_WhenGgufFileExists()
    {
        var validator = new GgufModelValidator(path => path == "models/phi.gguf");

        ModelValidationResult result = validator.Validate(new ChatOptions { ModelPath = "models/phi.gguf" });

        Assert.True(result.IsValid);
    }
}
