using Avalonia;
using System;
using System.CommandLine;
using System.IO;
using System.Threading.Tasks;

namespace CodeMade.Clock.App;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static async Task<int> Main(string[] args)
    {
        var skinFileArgument = new Argument<FileInfo?>(
            name: "skinfile",
            description: "Path to a skin file to load in the main window")
        {
            Arity = ArgumentArity.ZeroOrOne
        };

        var previewOption = new Option<FileInfo?>(
            aliases: new[] { "--preview", "-p" },
            description: "Launch in preview mode with the specified file");

        var verboseOption = new Option<bool>(
            aliases: new[] { "--verbose", "-v" },
            description: "Enable verbose logging");

        var rootCommand = new RootCommand("CodeMade Clock Application - A customizable desktop clock")
        {
            skinFileArgument,
            previewOption,
            verboseOption
        };

        rootCommand.SetHandler((FileInfo? skinFile, FileInfo? previewFile, bool verbose) =>
        {
            if (verbose)
            {
                Console.WriteLine("Verbose logging enabled");
            }

            if (previewFile != null)
            {
                if (!previewFile.Exists)
                {
                    Console.WriteLine($"Error: File '{previewFile.FullName}' does not exist.");
                    Environment.Exit(1);
                }

                if (verbose)
                {
                    Console.WriteLine($"Launching in preview mode with file: {previewFile.FullName}");
                }

                App.SetPreviewFile(previewFile.FullName);
            }
            else if (skinFile != null)
            {
                if (!skinFile.Exists)
                {
                    Console.WriteLine($"Error: File '{skinFile.FullName}' does not exist.");
                    Environment.Exit(1);
                }

                if (verbose)
                {
                    Console.WriteLine($"Loading skin file in main window: {skinFile.FullName}");
                }

                App.SetMainSkinFile(skinFile.FullName);
            }
            else if (verbose)
            {
                Console.WriteLine("Launching in normal mode");
            }

            BuildAvaloniaApp().StartWithClassicDesktopLifetime(Array.Empty<string>());
        }, skinFileArgument, previewOption, verboseOption);

        return await rootCommand.InvokeAsync(args);
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .With(new MacOSPlatformOptions()
            {
                ShowInDock = false,
            })
            .WithInterFont()
            .LogToTrace();
}
