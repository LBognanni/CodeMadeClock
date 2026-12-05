using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Headless;
using Avalonia.Markup.Xaml.Styling;
using Avalonia.Themes.Fluent;
using Avalonia.VisualTree;

namespace CodeMade.Clock.App.Tests;

[TestFixture]
public class ClockContextMenuTests
{
    [TestCase(1.0)]
    [TestCase(1.25)]
    [TestCase(2.0)]
    public async Task ClockMenu_ShowsAllItemsWithoutScrollButtons(double scaling)
    {
        await using var session = HeadlessUnitTestSession.StartNew(typeof(MenuTestApplication));
        await session.Dispatch(() =>
        {
            var menu = new ContextMenu { Classes = { "clockContextMenu" } };
            // Mirrors the context menu in MainWindow.axaml
            foreach (var header in new[] { "Always on Top", "Normal", "On Desktop", "Bigger", "Smaller", "Settings...", "Exit" })
                menu.Items.Add(new MenuItem { Header = header });
            menu.Items.Insert(5, new Separator());
            menu.Items.Insert(3, new Separator());

            var target = new Border { ContextMenu = menu };
            var window = new Window { Content = target, Width = 400, Height = 400 };
            var assemblyName = typeof(MainWindow).Assembly.GetName().Name;
            window.Styles.Add(new StyleInclude(new Uri($"avares://{assemblyName}/"))
            {
                Source = new Uri("avares://CodeMade.Clock.App/Styles/ClockContextMenu.axaml")
            });
            window.SetRenderScaling(scaling);
            window.Show();
            try
            {
                menu.Open(target);
                window.UpdateLayout();
                menu.UpdateLayout();
                var scroller = menu.GetVisualDescendants().OfType<ScrollViewer>().Single();
                Assert.Multiple(() =>
                {
                    Assert.That(scroller.VerticalScrollBarVisibility, Is.EqualTo(ScrollBarVisibility.Disabled));
                    Assert.That(scroller.GetVisualDescendants().OfType<RepeatButton>().Any(button => button.IsVisible), Is.False);
                    Assert.That(menu.GetVisualDescendants().OfType<MenuItem>().Count(item => item.Bounds.Height > 0), Is.EqualTo(7));
                    Assert.That(scroller.Extent.Height, Is.LessThanOrEqualTo(scroller.Viewport.Height));
                });
            }
            finally
            {
                menu.Close();
                window.Close();
            }
        }, CancellationToken.None);
    }

    public class MenuTestApplication : Application
    {
        public override void Initialize() => Styles.Add(new FluentTheme());
    }
}
