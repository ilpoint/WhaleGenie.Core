using System.Linq;
using WhaleGenie.Core.Execution;

namespace WhaleGenie.Core.Tests;

public class ActionSemanticsTimeoutTests
{
    [Theory]
    [InlineData("process.waitFor", 30000)]
    [InlineData("window.waitFor", 30000)]
    [InlineData("browser.goTo", 30000)]
    [InlineData("browser.waitForLoad", 30000)]
    public void A_cold_start_has_time_to_finish(string key, int milliseconds)
        => Assert.Equal(milliseconds, ActionSemanticsCatalog.Find(key)!.StepTimeoutMs);

    [Theory]
    [InlineData("script.pip", 600000)]
    [InlineData("script.nuget", 600000)]
    [InlineData("browser.switchTab", 5000)]
    public void A_waiting_action_names_the_step_timeout_it_uses(string key, int milliseconds)
    {
        var action = ActionSemanticsCatalog.Find(key)!;

        Assert.True(action.Waits);
        Assert.Equal(ActionTimeoutSource.Step, action.TimeoutSource);
        Assert.Equal(milliseconds, action.StepTimeoutMs);
    }

    [Fact]
    public void A_waited_url_has_the_three_comparison_switches()
    {
        var action = ActionSemanticsCatalog.Find("browser.waitForUrl")!;

        Assert.Equal(["caseSensitive", "trim", "multiline"],
            action.Parameters.Where(parameter => parameter.Name is "caseSensitive" or "trim" or "multiline")
                .Select(parameter => parameter.Name).ToArray());
    }
}
