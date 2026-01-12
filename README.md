# C# Basic OOP Topics

This project demonstrates all major C# Object-Oriented Programming (OOP) topics using a simple Console Application.

Each topic is implemented in its own file within the `Topics` directory, containing detailed explanations and comments.

## How to Run

You can run a specific topic example using the `dotnet run` command followed by the topic name.

**Syntax:**
```bash
dotnet run [TopicName]
```

**Examples:**

1. **Inheritance**:
   ```bash
   dotnet run Inheritance
   ```

2. **Properties**:
   ```bash
   dotnet run Properties
   ```

3. **Interfaces**:
   ```bash
   dotnet run Interfaces
   ```

## Available Topics

The topics are organized serially in the `Topics` folder for step-by-step learning:

| Order | Topic | File | Command | Description |
| :--- | :--- | :--- | :--- | :--- |
| **01** | Class & Object | `01_ClassExample.cs` | `Class` | Basics of classes and object creation. |
| **02** | Constructors | `02_Constructors.cs` | `Constructor` | Default, parameterized, and overloaded constructors. |
| **03** | Object Initializer | `03_ObjectInitializer.cs` | `ObjectInitializer` | Setting properties during object creation. |
| **04** | This Keyword | `04_ThisKeyword.cs` | `This` | Using `this` for field distinction and constructor chaining. |
| **05** | Properties | `05_Properties.cs` | `Properties` | Auto-implemented, full, read-only, and init-only properties. |
| **06** | Constants | `06_Constants.cs` | `Constants` | `const` vs `readonly`. |
| **07** | Access Modifiers | `07_AccessModifiers.cs` | `AccessModifiers` | Public, private, protected, internal, etc. |
| **08** | Static Concepts | `08_StaticExamples.cs` | `Static` | Static classes, members, and constructors. |
| **09** | Inheritance | `09_Inheritance.cs` | `Inheritance` | Basic inheritance and `base()` usage. |
| **10** | Abstract Class | `10_AbstractClass.cs` | `Abstract` | Abstract classes and methods. |
| **11** | Virtual/Override | `11_VirtualOverride.cs` | `Virtual` | Polymorphism with virtual/override. |
| **12** | Sealed Modifier | `12_SealedModifier.cs` | `Sealed` | Preventing inheritance. |
| **13** | New Modifier | `13_NewModifier.cs` | `New` | Method hiding (shadowing). |
| **14** | Casting | `14_Casting.cs` | `Casting` | Upcasting, downcasting, `is` and `as`. |
| **15** | Interfaces | `15_Interfaces.cs` | `Interfaces` | Interface implementation and multiple inheritance. |
| **16** | Indexer | `16_Indexers.cs` | `Indexer` | Using objects like arrays. |
| **17** | Anonymous Types | `17_AnonymousTypes.cs` | `Anonymous` | Inline types with `var`. |

## Project Structure

- **Program.cs**: The main entry point that routes commands to the appropriate topic.
- **Topics/**: Contains all the individual topic implementation files.
