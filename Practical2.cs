/* 
***** Questions *****

1. Discuss how does the fundamental concept of parallelism differ from concurrency?

    Parellesim refer to true simultanous execution. It typically requires mulitple processing unit such as multiple core to execute tasks at the
    exact same time.
    Concurrency is about task switching. It can gives the illusion of simultanous execution by quickly switching between task, even if only one processing unit is available.
    In summary, parallelism is about doing multiple things at once, while concurrency is about managing multiple things at once.


2. Analyse which types of parallelism are managed entirely by hardware without requiring
explicit programming or compilation changes.

    Bit-level parallelism
        This depends on the processor architecture, for example 32-bit or 64-bit.
    Instruction-level parallelism
        Techniques like pipelining, superscalar execution, and out-of-order execution. These technique are typically managed by the processor's control unit.

3. In parallel computing, how do data-level parallelism and task-level parallelism differ?

    Data-level parallelism (DLP)
        This refers to the ability to perform the same operation on multiple data elements simultaneously. Often said as SIMD (Single Instruction, Multiple Data).
    Task-level parallelism (TLP)
        This refers to the ability to perform different tasks simultaneously. Often said as MIMD (Multiple Instruction, Multiple Data).

4. Design the state space graph for Breadth First Search (BFS) to solve the eight puzzle
game using a parallel approach.


***** ********* *****
*/

// Section A //
using System.Collections.Concurrent; // for safety purpose on prevent multiple thread access the same data
// 1. Key-value data //
var dict = new ConcurrentDictionary<int, string>();
dict[1] = "orange"; // Direct assignment
dict.TryAdd(2, "banana"); // Returns false if key '2' already exists
Console.WriteLine("Concurrent Dictionary:"+String.Join(", ",dict));

// 2. FIFO queue //
var queue = new ConcurrentQueue<int>();
queue.Enqueue(1);
queue.Enqueue(2);
queue.TryDequeue(out int queue_result);
Console.WriteLine("Concurrent Queue:"+String.Join(", ",queue));

// 3. LIFO stack //
var stack = new ConcurrentStack<int>();
stack.Push(1);
stack.Push(2);
stack.TryPop(out int stack_result);
Console.WriteLine("Concurrent Stack:" + String.Join(", ", stack));