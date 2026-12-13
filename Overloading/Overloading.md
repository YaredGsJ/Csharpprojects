# Method Overloading in C#

## Definition

**Method overloading** means defining <u>multiple methods with the same name</u> in the same class, but with a <u>different parameter list</u>.

## Rules

- The method **name must be the same**.
- The parameters must differ in at least one of these:
  - **Number** of parameters (`Add(int, int)` vs `Add(int, int, int)`)
  - **Type** of parameters (`Add(int, int)` vs `Add(double, double)`)
  - **Order** of parameter types (`Add(int, string)` vs `Add(string, int)`)
- Changing **only the return type is NOT enough** to overload a method.
- The compiler picks the right method at <u>compile time</u> (also called **compile-time polymorphism**).