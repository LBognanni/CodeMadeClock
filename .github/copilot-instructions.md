# Coding Standards for CodeMade projects

- Use PascalCase for class names, method names, and properties.
- Use camelCase for local variables and method parameters.
- member variables should be private and use an underscore prefix (e.g., `_myVariable`).
- Use `var` when the type is obvious from the right-hand side of the assignment.
- Use file scoped namespaces.
- Use `using` directives at the top of the file.
- Use `async` and `await` for asynchronous methods.
- Use `IEnumerable<T>` instead of arrays or lists when possible.
- Use `IReadOnlyList<T>` for read-only collections.
- Use XML documentation comments for public methods and classes.

# Testing Guidelines
- Use NUnit for unit tests.
- Keep tests simple and focused on a single behavior.
- Only create tests that exercise the public API of the classes.
- You can snapshot test SKBitmap images awaiting the `.VerifySnapshot()` method of `SKBitmap`.
- Prefer using the integrated test runner rather than running tests from the command line.
- Examples of redundant tests:
  - Testing trivial getters and setters.
  - Testing that a class implements an interface.
  - Testing methods that are already covered by other tests.
- Unless explicitly asked, do not write tests that only exercise the constructor of a class.
- NEVER write tests that only have an `Assert.Pass()` statement.
- When testing complex behaviour, do write integration tests.
- Ensure test classes have at least one test method.
- If testing file system interactions, tests can create and delete files in a temporary directory (use `Path.GetTempPath()`), but ensure that the directory is cleaned up after the test runs.

# General Guidelines
- Keep methods short and focused on a single task.
- Use comments to explain complex logic, but avoid obvious comments.
- Avoid long refactoring sessions; make small, incremental changes. You can propose larger refactorings, but confirmation is needed before proceeding.
- Use meaningful names for variables, methods, and classes.
- When creating new functions, ensure the functionality is not already provided by existing methods.
- Do not generate a summary of the change
- NEVER create random Program.cs files to test code. Use the existing test framework and structure.

# UI Guidelines
- Use Avalonia for UI components.
- Follow Avalonia's MVVM pattern for separating UI and business logic.
- Use data binding for UI elements to connect to view models.
- ViewModels should implement `CodeMade.Reactive.ViewModel`
- See CodeMade.Reactive/README.md for more details.