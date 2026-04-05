using Eventbrite.Helpers;

namespace Eventbrite.Net.Tests;

public class SmokeTests
{
    [Fact]
    public void EventbriteOptions_IsInstantiable()
    {
        var options = new EventbriteOptions();

        Assert.NotNull(options);
    }
}
