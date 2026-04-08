using System.Runtime.InteropServices;
using CodeMade.ClockLib;

namespace CodeMade.Clock.App;

static class PathsProviderFactory
{
    public static IPathsProvider Create()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            return new MacOSPathsProvider();

        return new LinuxPathsProvider();
    }
}
