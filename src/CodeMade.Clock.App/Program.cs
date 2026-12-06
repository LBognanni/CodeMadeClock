using Avalonia;
using System;
using System.CommandLine;
using System.IO;

namespace CodeMade.Clock.App;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static int Main(string[] args)
    {
        var skinFileArgument = new Argument<FileInfo?>("skinfile")
        {
            Description = "Path to a skin file to load in the main window",
            Arity = ArgumentArity.ZeroOrOne
        };

        var previewOption = new Option<FileInfo?>("--preview", "-p")
        {
            Description = "Launch in preview mode with the specified file"
        };

        var verboseOption = new Option<bool>("--verbose", "-v")
        {
            Description = "Enable verbose logging"
        };

        var rootCommand = new RootCommand("CodeMade Clock Application - A customizable desktop clock")
        {
            skinFileArgument,
            previewOption,
            verboseOption
        };

        rootCommand.SetAction(parseResult =>
        {
            var skinFile = parseResult.GetValue(skinFileArgument);
            var previewFile = parseResult.GetValue(previewOption);
            var verbose = parseResult.GetValue(verboseOption);

            if (verbose)
            {
                Console.WriteLine("Verbose logging enabled");
            }

            if (previewFile != null)
            {
                if (!previewFile.Exists)
                {
                    Console.WriteLine($"Error: File '{previewFile.FullName}' does not exist.");
                    return 1;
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
                    return 1;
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

            return BuildAvaloniaApp().StartWithClassicDesktopLifetime(Array.Empty<string>());
        });

        return rootCommand.Parse(args).Invoke();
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
