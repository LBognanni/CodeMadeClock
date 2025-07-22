using System.Globalization;

namespace CodeMade.ClockLib.Tests;

[SetUpFixture]
public class TestInitialize
{
    [OneTimeSetUp]
    public void GlobalSetup()
    {
        // Set culture for consistent test results
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
    }
}
