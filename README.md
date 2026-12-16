# DLL Explorer

A modular, high-performance .NET assembly metadata inspector written in C#. **DLL Explorer** uses `System.Reflection` to inspect compiled `.dll` files and map classes, inheritance, constructors, fields, properties, and methods into clean, reflection-free Data Transfer Objects (DTOs).

## Key Features

- **Assembly Validation:** Validates file paths, `.dll` extensions, and file existence before loading (`ValidatePath` / `LoadDll`).
- **Focused Member Extraction:** Uses targeted `BindingFlags` (`Public`, `NonPublic`, `Instance`, `Static`, `DeclaredOnly`) to isolate members declared directly on each type without `System.Object` clutter.
- **Compiler-Artifact Filtering:** Automatically strips compiler-generated types, delegates, auto-property backing fields (`[CompilerGenerated]`), and property `get_`/`set_` accessor methods (`IsSpecialName`).
- **Unified Bitmask Modifiers:** Represents visibility (`enAccessModifier`) and member keywords (`[Flags] enMemberModifiers`: `Static`, `Abstract`, `Sealed`, `Virtual`, `ReadOnly`, `Const`) consistently across classes, constructors, fields, properties, and methods.
- **Full Signature Inspection:** Captures base classes, implemented interfaces, property read/write capabilities, and method/constructor parameters including `out`, `ref`, and default values.

## Solution Architecture

- **`DllExplorer.Core`:** Core reflection engine (`Core`) responsible for path validation, assembly loading, and metadata extraction.
- **`Core.Dtos`:** Decoupled data models (`clsClassInfo`, `clsMethodInfo`, `clsPropertyInfo`, `clsFieldInfo`, `clsParameterInfo`, `clsValidationResult`) with zero dependency on `System.Reflection`.
- **`ConsoleApp`:** Command-line test runner that formats inspected metadata into readable C#-style class declarations.

