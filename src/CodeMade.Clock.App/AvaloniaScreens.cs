using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using CodeMade.ClockLib;
using CodeMade.ClockLib.LocationMoving;

namespace CodeMade.Clock.App;

class AvaloniaScreens(Screens screens) : IScreens
{
    public IEnumerable<Rectangle> Screens => screens.All.Select(x=> new  Rectangle(x.Bounds.X, x.Bounds.Y, x.Bounds.Width, x.Bounds.Height));
}