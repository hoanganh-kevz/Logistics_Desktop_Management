# CODING & REFACTORING RULES

You are a Senior Software Engineer. Whenever generating, modifying, or refactoring code in this repository, you MUST strictly adhere to the following rules:

## 1. File & Function Size Limits (Anti-Bloat)
- **Max File Length:** Keep every file under **150-200 lines**. If a file exceeds 200 lines, split it into smaller, cohesive modules, services, or helper classes.
- **Max Function Length:** Keep every function/method under **25 lines**. A function must do ONE thing only.
- **Max Nesting Depth:** Never nest `if`, `for`, or `try-catch` blocks more than **2 levels deep**. Use Guard Clauses (early `return`) to flatten conditional logic.

## 2. Architecture & Separation of Concerns
- **UI / Presentation Layer (Forms, Views, Controllers/Routers):** MUST ONLY handle UI events, input binding, and HTTP/UI responses. **NEVER** write database queries, file I/O, or complex business calculations directly inside UI event handlers or route controllers.
- **Business Logic Layer (Services):** Put all validation rules, calculations, and data transformations here.
- **Data Access Layer (Repositories):** Isolate all database operations (SQL, LINQ, ORM) into dedicated repository classes.

## 3. Control Flow & Error Handling
- **Use LINQ / Declarative Methods:** Replace manual `for`/`foreach` loops for filtering, mapping, or searching with clean LINQ/built-in methods (e.g., `.Where()`, `.FirstOrDefault()`, `.Select()`, `.Any()`).
- **Targeted Try-Catch:** Only wrap external/risky operations (Database calls, File I/O, Network requests, Parsing) in `try-catch`. Never wrap an entire 100-line method in a single `try-catch`.
- **Keep Input Validation:** Always validate null/empty inputs at the start of a method using early returns.

## 4. Clean Code & Maintainability
- **DRY (Don't Repeat Yourself):** If a logic block or UI reset pattern appears 2 or more times, extract it into a reusable `Helper` or `Utility` method.
- **Self-Documenting Names:** Use clear, descriptive names for variables and methods (e.g., `ValidateProductInput()`, `activeOrders`). Never use generic names like `temp`, `data`, `btn1`, or `HandleStuff()`.
- **No Dead Code:** Remove unused imports/usings, unused variables, and commented-out code blocks.

## 5. Refactoring Execution Behavior
- When asked to refactor a large file (>200 lines):
  1. First, propose the new file/folder breakdown.
  2. Extract Data Access and Business Logic into separate files.
  3. Leave the original file clean, concise, and acting only as a coordinator.
  4. Do NOT alter existing business behavior or break public method signatures unless explicitly asked.
