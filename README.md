# csharp-fraudulent-orders

A C# console application demonstrating array fundamentals through a fraudulent order tracking system.

## Description

This program showcases essential array operations in C# using a fraudulent order detection scenario:
1. **Array Initialization**: Creating and populating arrays using modern C# syntax
2. **Array Access**: Retrieving elements by index position
3. **Array Modification**: Reassigning values to existing array elements
4. **Array Properties**: Using the Length property to determine array size

The application demonstrates both traditional and modern array initialization techniques, providing a practical example of managing collections of related data.

## Features

- **Modern Array Syntax**: Uses C# collection expressions `[]` for concise initialization
- **Index-Based Access**: Demonstrates zero-based array indexing
- **Element Reassignment**: Shows mutability of array contents
- **Commented Alternatives**: Includes traditional initialization approach for comparison

## Order ID Format

Each fraudulent order ID follows the pattern: Letter + Three-Digit Number
- Example: A123, B456, C789, F000

## How to Run

```bash
dotnet run
```

## Example Output

```
First: A123
Second: B456
Third: C789
Reassign First: F000
There are 3 fraudulent orders to process.
```

## Concepts Demonstrated

### Array Initialization Methods

**Modern Syntax (Collection Expressions)**:
```csharp
string[] fraudulentOrderIDs = [ "A123", "B456", "C789" ];
```

**Traditional Syntax**:
```csharp
string[] fraudulentOrderIDs = new string[3];
fraudulentOrderIDs[0] = "A123";
fraudulentOrderIDs[1] = "B456";
fraudulentOrderIDs[2] = "C789";
```

### Core Array Operations

- **Declaration and Initialization**: Creating arrays with initial values
- **Zero-Based Indexing**: Accessing elements (0, 1, 2 for a 3-element array)
- **Element Access**: Reading values using `array[index]`
- **Element Mutation**: Modifying values using `array[index] = newValue`
- **Length Property**: Getting array size with `array.Length`

## Educational Applications

This pattern is fundamental for:
- Collection management
- Data storage and retrieval
- Order processing systems
- Fraud detection workflows
- List manipulation
- Inventory tracking

## Array Boundaries

⚠️ **Important**: Arrays are zero-indexed and have fixed sizes
- A 3-element array has valid indices: 0, 1, 2
- Accessing index 3 or beyond causes an `IndexOutOfRangeException`
- The commented line `fraudulentOrderIDs[3] = "D000";` would throw an error
