# SeaMath

**A C language extension, an interpreter, and an integrated text editing environment.**

SeaMath is an extensible development ecosystem built around **GateCLang**, a C#-based interpreter, combining C programming, dynamic vectorization, and an integrated editing environment.

## The Ecosystem

### SeaMath – Extend C with Vectorization

SeaMath extends familiar C syntax with dynamic vector operations through the `sea` type.

- C-compatible syntax and standard library support.
- Dynamic vectorization and runtime type validation.
- Seamless integration of native C and C# modules.

### GateCLang – The Interpreter Engine

A full C#-based interpreter providing the language infrastructure behind SeaMath.

- Extensible language architecture.
- Runtime interpretation and type handling.
- Support for custom modules and language extensions.

### GatePad – The Editing Environment

A dedicated text editing environment designed to support development within the SeaMath ecosystem.

- Syntax-aware source code editing.
- Extensible plugin architecture.
- Integration with SeaMath and GateCLang tools.

## Example

```c
// Scalar operations
x = 2;
y = 3;
z = x + y;

// Dynamic vector operations
x = {1, 2, 3};
y = {4, 5, 6};

z = x + y;
```

When vector values are involved, operations are automatically evaluated as vector operations.

## Architecture

- **SeaMath** – The language extension and vectorization capabilities.
- **GateCLang** – The C# interpreter and language infrastructure.
- **GatePad** – The integrated text editing environment.
- **Native Modules** – Extend functionality using C and C#.

## Getting Started

Clone the repository and follow the build instructions provided in the project.

## License

See [LICENSE](LICENSE) for licensing information.