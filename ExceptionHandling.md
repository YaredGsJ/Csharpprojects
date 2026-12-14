# Exception Handling in C#

## What is an Exception?

An **exception** is an unexpected event that disrupts the program's normal flow of execution.

Exceptions can be handled using `try`, `catch`, and `finally`.

---

## Handling Exceptions

### 1. `try { }`
- Encloses the suspected block of code where an exception might occur.

### 2. `catch (ExceptionClass exobj) { }`
- Defines what happens when the exception occurs.
- The exception object (`exobj`) gives access to useful members:
  - `Message`
  - `StackTrace` (printing the stack trace)
  - `TargetSite`
  - logging methods

### 3. `finally { }`
- Runs the final statements after `try`/`catch`.
- **Always runs**, whether or not an exception occurs.

### Structure

```csharp
try
{
    // code where an exception might occur
}
catch (ExceptionClass exobj)
{
    // exception definition and handling statements
}
finally
{
    // always executed
}
```

---

## Error vs. Exception

| | Error | Exception |
|---|---|---|
| Meaning | A wrong doing that can't be handled, but must be **fixed** | An unexpected event that can be **handled** at runtime |
| Example | `name = "Hagos";` — a variable must be strongly typed with a data type | `DivideByZeroException` |
| Fix | `string name = "Hagos";` | Use `try` / `catch` / `finally` |

---

## Types of Exceptions

### 1. System Exceptions
Exceptions derived from the `Exception` class, built into .NET. Examples:
- `DivideByZeroException`
- `NullReferenceException`
- `IndexOutOfRangeException` (out-of-bounds access)
- `OutOfMemoryException`

### 2. Application Exceptions
Exceptions defined by the **developer**, from the application or a custom class.
