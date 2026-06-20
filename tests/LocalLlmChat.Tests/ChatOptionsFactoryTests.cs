using LocalLlmChat.Configuration;

namespace LocalLlmChat.Tests;

public class ChatOptionsFactoryTests
{
    [Fact]
    public void Create_UsesDefaults_WhenNothingProvided()
    {
        var options = ChatOptionsFactory.Create(args: null, environment: new Dictionary<string, string?>());

        Assert.Equal("models/model.gguf", options.ModelPath);
        Assert.Equal(2048u, options.ContextSize);
        Assert.Equal(0, options.GpuLayerCount);
    }

    [Fact]
    public void Create_PrefersCommandLineArgument_OverEnvironment()
    {
        var env = new Dictionary<string, string?> { [ChatOptionsFactory.ModelPathEnv] = "/from/env.gguf" };

        var options = ChatOptionsFactory.Create(new[] { "/from/arg.gguf" }, env);

        Assert.Equal("/from/arg.gguf", options.ModelPath);
    }

    [Fact]
    public void Create_ReadsModelPathFromEnvironment_WhenNoArgument()
    {
        var env = new Dictionary<string, string?> { [ChatOptionsFactory.ModelPathEnv] = "/models/phi.gguf" };

        var options = ChatOptionsFactory.Create(args: null, env);

        Assert.Equal("/models/phi.gguf", options.ModelPath);
    }

    [Fact]
    public void Create_ParsesNumericEnvironmentValues()
    {
        var env = new Dictionary<string, string?>
        {
            [ChatOptionsFactory.ContextSizeEnv] = "4096",
            [ChatOptionsFactory.GpuLayersEnv] = "20",
            [ChatOptionsFactory.MaxTokensEnv] = "512",
        };

        var options = ChatOptionsFactory.Create(args: null, env);

        Assert.Equal(4096u, options.ContextSize);
        Assert.Equal(20, options.GpuLayerCount);
        Assert.Equal(512, options.MaxTokens);
    }

    [Fact]
    public void Create_FallsBackToDefault_ForUnparsableNumbers()
    {
        var env = new Dictionary<string, string?> { [ChatOptionsFactory.ContextSizeEnv] = "not-a-number" };

        var options = ChatOptionsFactory.Create(args: null, env);

        Assert.Equal(2048u, options.ContextSize);
    }
}
