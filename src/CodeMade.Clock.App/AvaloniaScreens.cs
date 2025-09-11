using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using CodeMade.ClockLib;
using CodeMade.ClockLib.LocationMoving;

namespace CodeMade.Clock.App;

class AvaloniaScreens(Screens screens) : IScreenProvider
{
    public IEnumerable<Screen> AllScreens => screens.All.Select(x=>
        new Screen(
            new Rectangle(x.Bounds.X, x.Bounds.Y, x.Bounds.Width, x.Bounds.Height),
            (float)x.Scaling
        ));
}