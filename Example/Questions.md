# Deferred Execution
Definition: The query or operation is not executed at the time it is defined. Instead, the logic of the query is stored, and the execution is delayed until the results are actually needed, typically when the query variable is iterated over (e.g., in a foreach loop) or when an immediate execution method is called.
# Characteristics:
Common with methods returning IEnumerable<T> or IQueryable<T>, such as Select, Where, OrderBy.
Allows for efficient resource usage as data is processed only when required.
    List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
    var evenNumbersQuery = numbers.Where(n => n % 2 == 0); // Deferred execution - query not run yet

    numbers.Add(6); // This change will be reflected when the query executes

    foreach (var num in evenNumbersQuery) // Execution happens here
    {
        Console.WriteLine(num); // Output: 2, 4, 6
    }
*************************************
# Immediate Execution
Definition: The query or operation is executed as soon as it is defined, and the results are materialized (e.g., stored in memory) at that point.
# Characteristics:
Typically occurs with methods that return a single value (e.g., Count, First, Max, Average) or methods that force materialization into a collection (e.g., ToList, ToArray, ToDictionary).
The results are a snapshot of the data at the time of execution. Subsequent changes to the underlying data source will not affect the already materialized results.

    List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };
    List<int> evenNumbersList = numbers.Where(n => n % 2 == 0).ToList(); // Immediate execution - query run and results stored

    numbers.Add(6); // This change will NOT be reflected in evenNumbersList

    foreach (var num in evenNumbersList) // Iterating over the materialized list
    {
        Console.WriteLine(num); // Output: 2, 4
    }