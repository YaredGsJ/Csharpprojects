###### Group Members 
##### 1. Yared Gebreslassie Haftu ID: UUR00479/16
##### 2. Duoth Chiok Guek ID: UU92225R

# Window Programming Pre-Mid-Mock-Questions

## Introduction

This assignment answers ten questions on software development methodologies and principles, the .NET architecture, C#, and Windows desktop programming. Each answer states the main idea first, then supports it with reasons and examples.

## Part 1: Software Development, Methodologies & Principles

### 1. Choosing the Right SDLC Model

**Answer in brief:** Project (A), the aircraft flight-control software, is best suited to **Waterfall (or Spiral)**. Project (B), the startup food-delivery app, is best suited to **Agile/Scrum**.

**Project A: Commercial aircraft flight-control software**
- The requirements are **fixed and stable** because they come from safety regulations and certification standards, which is where **Waterfall** performs best.
- The system is **high-risk and mission-critical**, so the **Spiral** model is also a strong choice. It is **risk-driven** and has a dedicated **Risk Analysis** phase in every loop.
- Waterfall provides **clear milestones, deliverables and documentation**, which regulators require.
- **Testing timing:** testing is extensive and formal, and verification is completed before deployment. A failure after release could cost lives, so quality cannot be traded for speed.

**Project B: Startup food-delivery mobile app**
- The **requirements change rapidly** because of market feedback, competitors and new feature ideas.
- **Agile/Scrum** uses **short sprints** and **continuous customer feedback**, which gives a faster **time-to-market** and higher customer satisfaction.
- The **risk tolerance is higher**, since a defect can be corrected in the next sprint.
- **Testing timing:** testing is **continuous**, inside every sprint, supported by **automated tests and continuous integration**.

**How the decision factors influence the choice**
- **Project size and complexity:** the aircraft software is large and complex, while the food app is small to medium.
- **Requirements stability:** fixed for the aircraft software, rapidly changing for the food app.
- **Risk tolerance:** very low for the aircraft software, high for the food app.
- **Timing of testing:** late, formal and exhaustive for the aircraft software, early and continuous for the food app.

### 2. The Hidden Trade-offs of Rapid Application Development

**Answer in brief:** RAD delivers quickly, but it replaces deep planning with prototyping. That is why it is unsuitable for large-scale or mission-critical systems and why it carries a **risk of reduced scalability**.

**Why skipping upfront planning reduces scalability**
- RAD focuses on **prototyping over heavy planning** and on **time-boxed delivery**, so prototypes are built to show features quickly, not to handle growth.
- Without a solid **architecture**, the system struggles as users, data and features increase, so **performance and maintainability** suffer.
- The shortcuts create **architectural (technical) debt** that must later be paid back through costly redesign.

**Connection to the other RAD challenges**
- **Time-boxed delivery:** deadlines pressure the team to cut corners, so design depth and quality are sacrificed.
- **High user availability:** RAD depends on constant user feedback. If users are unavailable, the prototype drifts away from real needs.
- **Lack of deep risk analysis:** technical risks such as security and system failure are discovered late, when they are expensive to fix.
- **Reliability and availability problems:** with little time for deep design and testing, large systems become less reliable.

**Conclusion:** RAD is excellent for small, low-risk business applications. For large or critical systems, the architectural debt and the missing risk analysis make it a poor choice.

### 3. Balancing Software Development Principles

**Answer in brief:** Yes. Applying **DRY** or **Separation of Concerns** too aggressively can violate **KISS** and **YAGNI**.

**Why this happens**
- **DRY** encourages removing duplication through abstraction, and **Separation of Concerns** encourages splitting a program into layers and modules.
- **KISS** requires avoiding unnecessary complexity, and **YAGNI** requires not building features before they are needed.
- When a developer pushes DRY and Separation of Concerns too far, the result is **extra abstractions, layers and classes** that make a simple program hard to read.

**Hypothetical example of over-engineering**
A program only needs to **add two numbers** entered in a form. The developer instead creates an `IOperation` interface, an `AddOperation` class, an `OperationFactory`, a `CalculatorService`, a `CalculatorRepository`, a `CalculatorController` and a dependency-injection container. The justification is "reuse" (DRY), "separate layers" (Separation of Concerns) and "we may need subtraction and history later".

**Principles violated**
- **KISS:** a three-line task becomes seven classes, which are harder to read, debug and maintain.
- **YAGNI:** subtraction, history and storage were never requested, so the code contains features that may never be needed.

**Lesson:** principles are **engineering trade-offs, not rules to maximize**. Abstraction should be added when real duplication or real complexity appears, not in advance.

### 4. The Economics of Testing and Code Quality

**Answer in brief:** The cost of correcting an error is lowest in the early stages of the SDLC and highest after deployment, because every later stage builds more work on top of the mistake.

**Why the cost grows over time**
- A defect found in **requirements or design** needs only a **document change**.
- If it survives into **coding and testing**, the **design, code, test cases and documentation** must all be redone.
- After **deployment**, the cost also includes **customer impact, downtime, emergency patches, redeployment, user retraining and damage to reputation**.
- In the Waterfall model, testing happens late, so early defects **compound into design and code flaws** before they are caught.

**How TDD, CI and code reviews keep the cost low**
- **Test-Driven Development (TDD):** tests are written before the code, so defects are caught minutes after they are introduced, and the tests protect against regressions.
- **Continuous Integration:** every commit is built and tested automatically, so integration problems appear early.
- **Regular peer code reviews:** a second developer finds logic errors, poor design, missing error handling and standards violations before the code is merged.
- Together these practices move testing to the earliest and cheapest stage.

**Conclusion:** the cost of error correction is **least in the early stages** (requirements, analysis and design) of the SDLC.

## Part 2: .NET Architecture, C#, and Window Programming

### 5. MSIL, JIT, and the Platform Independence Paradox

**Answer in brief:** MSIL is CPU-independent, but the runtime and libraries that execute it in the traditional .NET Framework are Windows-specific, so the application as a whole is platform-dependent.

**Why the .NET Framework is platform-dependent**
- A **platform** is the combination of the **operating system and the CPU architecture**.
- **MSIL** is only intermediate code. It cannot run on its own and needs the **CLR** to execute it.
- The traditional **.NET Framework** (CLR plus class libraries) uses **Windows-specific APIs** such as GDI+, COM, MSMQ, IIS and WMI, and it runs only on Windows.

**The key distinction**
- **MSIL (intermediate code):** CPU-independent.
- **JIT compiler:** converts MSIL into native code for the current CPU at run time.
- **CLR, libraries and Windows APIs:** OS-dependent (Windows only).

**How Mono changed this**
- **Mono** is a third-party, cross-platform implementation of the .NET runtime, originally developed by Novell and now part of Micro Focus.
- It provides its own runtime and class libraries for Linux, macOS and other systems, so the same MSIL can run on any operating system that has Mono.
- This makes .NET applications platform-independent, in the same way Java bytecode runs on the JVM.

### 6. Managed vs. Unmanaged Code and Language Interoperability

**Answer in brief:** Managed code runs under CLR control, which removes the memory and type problems of Win32 code. MSIL and the CTS let different languages work together.

**Problems of unmanaged (Win32) code**
- No memory protection or type safety.
- Reliability and safety problems.
- No metadata.
- Compiled to machine-dependent code, so it is hard to port between platforms.

**Protection offered by managed code**
- **Garbage collection** frees memory automatically.
- **Type safety** prevents irregular use of types.
- **Array bounds checking** stops out-of-range memory access.
- **Metadata** tells the CLR what every type and member is.
- **Exception handling and security** are provided by the runtime.
- Code is compiled to portable **MSIL**, so it moves between platforms.

**C# and VB.NET in one application**
- **MSIL:** both languages compile to the same intermediate language, so their code can be linked into one program.
- **Common Type System (CTS):** it defines the data types and operations the CLR supports. For example, `string` in C# and `String` in VB.NET map to the same underlying type, `System.String`.
- All types derive from **System.Object**, and both languages share the same value-type and reference-type rules. This prevents data conflicts and also allows cross-language inheritance and exception handling.

### 7. Solving "DLL Hell": Assemblies, Manifests, and Namespaces

**Answer in brief:** In "DLL Hell", installing one application overwrote a shared DLL and broke another application. .NET solves this with versioned, self-describing assemblies.

**How .NET solves the problem**
- **Assemblies:** the unit of deployment (.exe or .dll). They hold MSIL, metadata and resources, define type, version and security boundaries, and carry a unique version number.
- **Manifest and metadata:** the manifest stores the assembly's version, identity and references, so the CLR loads exactly the version that an application needs.
- **Strong names:** a unique identity made of name, version, culture and public key, so two different assemblies cannot be confused.
- **Global Assembly Cache (GAC):** a machine-wide cache for shared assemblies. An assembly needs a strong name to be placed there, and several versions can be stored side by side.
- **Private vs. shared assemblies:** private assemblies live in the application's own folder and avoid conflicts, while shared assemblies are registered in the GAC.
- **Side-by-side execution:** different applications can use different versions of the same assembly at the same time.

**Why "Namespace" and "Assembly" are not interchangeable**
- A **namespace** is a **logical grouping** of classes. It organizes code, avoids name conflicts, and can span multiple assemblies.
- An **assembly** is a **physical grouping**, a .exe or .dll file that is the unit of deployment and versioning. It can contain multiple namespaces.
- For example, `System.Data` is a namespace, while the DLL file that contains it is an assembly.

### 8. Abstraction in Data Access: ADO.NET vs. Entity Framework and LINQ

**Answer in brief:** Raw ADO.NET gives full control but requires a lot of manual, error-prone work. Entity Framework and LINQ raise the level of abstraction and trade some control for productivity.

**Why raw DataSets and manual connections are error-prone**
- Developers had to open connections manually, create a **DataSet** to fetch or submit data, and convert data between the DataSet and .NET objects in both directions.
- Hand-written SQL strings and manual table-to-object mapping lead to typing mistakes, type mismatches, forgotten connection closing and repetitive code.
- SQL mistakes are found only at run time, because SQL is just text inside the program.

**What developers gain from Entity Framework (ORM)**
- Database tables are **automatically translated into .NET objects**, so developers work with objects instead of SQL.
- Connections, fetching, updating and conversion are automated, which gives less code, fewer errors and faster development.
- **LINQ** provides one standard query syntax inside C# that works across **SQL, XML and in-memory collections**, with compile-time checking.

**Possible trade-offs**
- Less control over the exact SQL that is generated.
- Possible performance overhead for complex queries or large data operations.
- A learning curve, and the risk of ignoring what actually happens in the database.

### 9. Under the Hood of Event-Driven Programming

**Answer in brief:** A console application follows a fixed sequence from `Main()` to its end. A Windows Forms application is driven by events, so it waits in a main loop for the user.

**Trace from the Button click to the running code**
1. **User action:** the user clicks the Button. This is an **event**, a signal that something has happened, and the operating system detects the mouse input.
2. **Main loop:** `Application.Run(...)` starts the **main (message) loop**, which keeps listening for events.
3. **Dispatch:** the operating system sends the click message to the application, and the loop passes it to the Button control.
4. **Event listener:** the control detects the trigger and **raises its `Click` event**.
5. **Delegate:** the event is based on a **delegate** (`EventHandler`), a type-safe reference to methods. It holds the list of methods subscribed to the event.
6. **Binding:** the handler was attached earlier, either by the designer or in code, for example `button1.Click += button1_Click;` or with a **lambda expression** such as `button1.Click += (s, e) => MessageBox.Show("Hi");`.
7. **Event handler:** the callback `button1_Click(object sender, EventArgs e)` runs, which is the code the programmer wrote.
8. **Return to the loop:** control goes back to the main loop to wait for the next event.

```csharp
public Form1()
{
    InitializeComponent();
    button1.Click += button1_Click;   // bind the handler to the event
}

private void button1_Click(object sender, EventArgs e)   // event handler
{
    label1.Text = "Button clicked!";
}
```

### 10. Designing Desktop Interfaces: SDI vs. MDI vs. Explorer

**Choice of interface style**
- **Quick unit-converter utility → SDI.** It is a simple, single-task application with one window, like Calculator or Notepad.
- **Multi-window financial spreadsheet editor → MDI.** One parent window holds several child windows (the reports) with a shared menu and toolbar, like Word or Excel.
- **Employee directory by department hierarchy → Explorer Interface.** The hierarchy appears in a **TreeView** on the left and the selected node's details in a **ListView** on the right, like Windows Explorer.

**What happens when an MDI parent form is closed**
- All of its **child forms are closed (unloaded) as well**, because of the parent-child relationship.
- Child forms are displayed only inside the boundaries of the parent form.
- To build it, set the parent's `IsMdiContainer = true` and set each child's `MdiParent = this`.

**Using Container Controls to organize the UI**
- **Panel:** groups controls into a region, such as a toolbar area or main content area.
- **GroupBox:** groups related controls under a caption, such as the "Conversion Type" radio buttons in the unit converter.
- **TabControl:** separates content into tabs, such as Summary, Details and Charts for each report in the spreadsheet editor.
- **SplitContainer:** divides the window into two resizable panes. In the employee directory, the left pane holds the TreeView of departments and the right pane holds the ListView of employee details.

