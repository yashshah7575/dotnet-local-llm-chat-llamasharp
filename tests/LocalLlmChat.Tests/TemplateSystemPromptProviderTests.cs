using LocalLlmChat.Prompts;

namespace LocalLlmChat.Tests;

public class TemplateSystemPromptProviderTests
{
    [Fact]
    public void GetSystemPrompt_ReturnsDefault_WhenNoneProvided()
    {
        var provider = new TemplateSystemPromptProvider(null);

        Assert.False(string.IsNullOrWhiteSpace(provider.GetSystemPrompt()));
    }

    [Fact]
    public void GetSystemPrompt_ReturnsCustomPrompt_WhenProvided()
    {
        var provider = new TemplateSystemPromptProvider("  You are a pirate.  ");

        Assert.Equal("You are a pirate.", provider.GetSystemPrompt());
    }

    [Fact]
    public void GetSystemPrompt_FallsBackToDefault_ForWhitespace()
    {
        var provider = new TemplateSystemPromptProvider("   ");

        Assert.False(string.IsNullOrWhiteSpace(provider.GetSystemPrompt()));
    }
}
