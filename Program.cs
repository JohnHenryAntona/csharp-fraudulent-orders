/*
Fraudulent Order Tracking System
Demonstrates fundamental array operations including initialization, access, modification,
and property usage through a practical fraud detection scenario.
Showcases both traditional and modern C# array syntax.
*/

/*
   Traditional Array Initialization Approach:
   This commented code shows the older method of creating and populating arrays
   where you declare the array with a fixed size, then assign values to each index.
   
string[] fraudulentOrderIDs = new string[3];

fraudulentOrderIDs[0] = "A123";
fraudulentOrderIDs[1] = "B456";
fraudulentOrderIDs[2] = "C789";
// fraudulentOrderIDs[3] = "D000";  // This would cause IndexOutOfRangeException (array only has 3 elements)
*/

// Modern array initialization using C# collection expressions (concise syntax)
// Creates an array of 3 fraudulent order IDs that need to be processed
string[] fraudulentOrderIDs = [ "A123", "B456", "C789" ];

// Access and display the first element (index 0)
// Arrays in C# are zero-indexed, so the first element is at position 0
Console.WriteLine($"First: {fraudulentOrderIDs[0]}");

// Access and display the second element (index 1)
Console.WriteLine($"Second: {fraudulentOrderIDs[1]}");

// Access and display the third element (index 2)
Console.WriteLine($"Third: {fraudulentOrderIDs[2]}");

// Demonstrate array mutability by reassigning the first element
// Arrays are mutable, so existing elements can be modified after initialization
fraudulentOrderIDs[0] = "F000";

// Display the updated value of the first element to confirm the reassignment
Console.WriteLine($"Reassign First: {fraudulentOrderIDs[0]}");

// Use the Length property to dynamically determine the number of elements in the array
// Length is useful for loops and validation without hard-coding array size
Console.WriteLine($"There are {fraudulentOrderIDs.Length} fraudulent orders to process.");