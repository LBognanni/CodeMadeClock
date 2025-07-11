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

# General Guidelines
- Keep methods short and focused on a single task.
- Use comments to explain complex logic, but avoid obvious comments.
- Avoid long refactoring sessions; make small, incremental changes. You can propose larger refactorings, but confirmation is needed before proceeding.
- Use meaningful names for variables, methods, and classes.
- When creating new functions, ensure the functionality is not already provided by existing methods.
- Do not generate a summary of the change