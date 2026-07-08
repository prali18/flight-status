using FlightStatus.Api.Models;

namespace FlightStatus.Tests.Models;

public class UnifiedFlightStatusTests
{
    [Fact]
    public void UnifiedFlightStatus_ContainsAllExpectedValues()
    {
        var expectedValues = new[] { "OnTime", "Delayed", "Cancelled", "Diverted", "Unknown" };

        var actualValues = Enum.GetNames<UnifiedFlightStatus>();

        Assert.Equal(expectedValues, actualValues);
    }

    [Fact]
    public void UnifiedFlightStatus_HasCorrectIntegerValues()
    {
        Assert.Equal(0, (int)UnifiedFlightStatus.OnTime);
        Assert.Equal(1, (int)UnifiedFlightStatus.Delayed);
        Assert.Equal(4, (int)UnifiedFlightStatus.Unknown);
    }
}
