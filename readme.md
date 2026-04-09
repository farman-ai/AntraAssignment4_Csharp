# Assignment 04 – C# Generics

## Prerequisites

| Requirement | Version |
|---|---|
| .NET SDK | 8.0 or higher |
| IDE (optional) | Visual Studio 2022 / VS Code / Rider |

Check your .NET version:
```bash
dotnet --version
```

---

## Project Structure

```
AIISGNMENT04/
├── Collections/
│   ├── MyStack.cs          # Q1 – Generic Stack (LIFO)
│   └── MyList.cs           # Q2 – Generic List
├── Interfaces/
│   └── IRepository.cs      # Repository interface
├── Models/
│   ├── Entity.cs           # Base entity with Id
│   └── Student.cs          # Student model
├── Repositories/
│   └── GenericRepository.cs # Q3 – Generic Repository (CRUD)
├── Services/
│   └── MenuService.cs      # Interactive console menu
├── Program.cs              # Entry point
└── AIISGNMENT04.csproj
```

---

## How to Run

### 1. Clone / Extract the project
```bash
unzip AIISGNMENT04.zip
cd AIISGNMENT04
```

### 2. Restore dependencies
```bash
dotnet restore
```

### 3. Build the project
```bash
dotnet build
```

### 4. Run the application
```bash
dotnet run
```

---

## Using the Application

When the app starts you will see a **Main Menu**:

```
=== ASSIGNMENT 04: MAIN MENU ===
1. MyStack Operations (Q1)
2. MyList Operations (Q2)
3. Repository Operations (Q3)
0. Exit
```

### Option 1 – MyStack (Q1)
Tests the generic `MyStack<T>` LIFO data structure.

| Choice | Action |
|---|---|
| 1 | Push a string value onto the stack |
| 2 | Pop and display the top value |
| 3 | Display current item count |
| 0 | Back to main menu |

### Option 2 – MyList (Q2)
Tests the generic `MyList<T>` custom list.

| Choice | Action |
|---|---|
| 1 | Add a value |
| 2 | Remove item at index |
| 3 | Check if a value exists |
| 4 | Insert value at a specific index |
| 5 | Find value at a specific index |
| 0 | Back to main menu |

### Option 3 – Student Repository (Q3)
Tests `GenericRepository<Student>` with full CRUD operations.

| Choice | Action |
|---|---|
| 1 | Add a new Student (enter ID, Name, Dept, CGPA, Email, Phone) |
| 2 | Remove a student by ID |
| 3 | View all students |
| 4 | Find a student by ID |
| 5 | Save (commit to data source) |
| 0 | Back to main menu |

---

## Example Run

```
Select Choice: 1          ← Enter MyStack menu

Value to push: Hello
Value to push: World

Select Choice: 2          ← Pop
Popped: World

Select Choice: 3          ← Count
Count: 1
```

---

## Troubleshooting

| Problem | Solution |
|---|---|
| `dotnet: command not found` | Install .NET SDK from https://dotnet.microsoft.com/download |
| Build errors | Run `dotnet restore` before `dotnet build` |
| Input parse error in Repo menu | Enter a valid integer for ID and a decimal (e.g. `3.85`) for CGPA |# AntraAssignment4_Csharp
