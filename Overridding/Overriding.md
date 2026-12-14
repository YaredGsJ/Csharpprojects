# Overriding in C#

**Overriding** lets a derived class replace the behavior of an inherited method.

- The base method must be marked **`virtual`** (or `abstract`/`override`).
- The derived method must use the **`override`** keyword.
- Signature, return type, and accessibility must **match** the base method.
- **`base.Method()`** calls the parent's version.
- Without `override`, you get **hiding** (`new`), not overriding.
