# CodeMade Clock

AI agent instructions

## Project Overview

CodeMade.Clock.App is a vector graphics library and clock application built in C# with .NET 10. The project consists of:

- **CodeMade.Graphics**: Core graphics library built on SkiaSharp for rendering vector shapes, layers, and transformations
- **CodeMade.Graphics.Tests**: NUnit-based test suite with snapshot testing using Verify.ImageMagick
- **CodeMade.Clock.App/**: Avalonia-based clock application that uses the graphics library

The graphics library supports various shapes (Circle, Rectangle, Donut, Text, generic polygons), layers with transformations, and advanced effects like Gaussian blur and rotate-repeat patterns.

## Development Commands

### Building and Testing
```bash
# Build the solution
dotnet build src/CodeMade.Clock.sln

# Run all tests  
dotnet test src/CodeMade.Graphics.Tests/

# Run a specific test class
dotnet test src/CodeMade.Graphics.Tests/ --filter "TestClass=CircleShapeTests"

# Run a specific test method
dotnet test src/CodeMade.Graphics.Tests/ --filter "FullyQualifiedName~CircleShapeTests.Circle_WithRadius_ShouldHaveCorrectRadius"
```

### Snapshot Test Management
The test suite uses snapshot testing for visual verification. When tests fail due to visual changes:

```bash
# Approve all received snapshots (promotes .received.png to .verified.png)
cd src/CodeMade.Graphics.Tests/snapshots
./approve.sh
```

### Releasing

Releases are built by `.github/workflows/release.yml`. The version lives in `<VersionPrefix>` in `src/Directory.Build.props`.

- **Release:** bump `<VersionPrefix>` in a `:bookmark: Release vX.Y.Z` commit and merge it to `main`. Then tag `vX.Y.Z` and push the tag. The build fails if the tag and `<VersionPrefix>` differ. The workflow creates a **draft** release with the Windows installer, Linux AppImage and macOS DMG, and release notes listing the commit subjects since the last full release (the `:bookmark:` release commit is left out); review it and publish it by hand on GitHub.
- **Beta:** every push to a branch other than `main` publishes a `vX.Y.Z-beta.N` prerelease. The in-app update check only looks at the latest full release, so betas never trigger an update notice.

To see the version a local build gets, run `task version` (add `VERSION_SUFFIX=beta.1` to see a beta version). To preview the release notes, run `task release-notes`.

### Project Structure
- `src/CodeMade.Graphics/`: Core graphics library with shapes, layers, and rendering
- `src/CodeMade.Graphics.Tests/`: Unit and integration tests with snapshot verification
- `docs/`: Comprehensive documentation for all graphics components
- `src/CodeMade.Clock.App/`: Avalonia UI application for the clock

## Architecture

### Core Components
- **Canvas**: Root container for rendering, manages SKSurface and coordinate systems
- **Layer**: Base container for shapes and other layers, supports transformations (position, rotation)
- **Shape**: Base class for all drawable elements (circles, rectangles, text, etc.)
- **FontCache**: Manages font loading and caching for text rendering

### Layer Types
- `Layer`: Basic transparent container with transformation support
- `SolidLayer`: Layer with background color
- `GaussianBlurLayer`: Applies blur effects to contained elements  
- `RotateRepeatLayer`: Draws content multiple times at different rotation angles
- Time-based layers: `HoursLayer`, `MinutesLayer`, `SecondsLayer`

### Shape Types
- `CircleShape`: Circular shapes with gradient support
- `RectangleShape`: Rectangular shapes with various gradient types
- `DonutShape`: Ring/donut shapes with inner/outer radius
- `TextShape`: Text rendering with font and alignment options
- `Shape`: Generic polygon defined by vertices
- `BitmapShape`: Image/bitmap rendering

## Testing Guidelines

- Uses NUnit framework with `Verify.ImageMagick` for snapshot testing
- End-to-end tests render to `SKBitmap` and verify against stored `.verified.png` files
- Test failures generate `.received.png` files for visual comparison
- Use `await bitmap.VerifySnapshot()` for image verification
- Focus tests on public API behavior, avoid testing trivial getters/setters

## Coding Standards

- Use PascalCase for classes, methods, properties
- Use camelCase for local variables and parameters  
- Private fields use underscore prefix (`_fieldName`)
- File-scoped namespaces
- Nullable reference types enabled
- XML documentation for public APIs
- `var` when type is obvious from assignment
- Write unit tests for all new features and bug fixes
- Write tests before implementing new functionality (TDD approach)