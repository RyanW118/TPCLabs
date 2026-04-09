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
using System;
using System.Collections.Concurrent; // for safety purpose on prevent multiple thread access the same data
using System.Runtime.InteropServices;
using System.Threading;
internal class Program
{

    private static void Main(string[] args)
    {
        // task1();
        // task2();
        // task3();
        Execute_Async();
        Task.Delay(4000).Wait(); //synchronous
    }
    static void task1()
    {
        // 1. Key-value data //
        var dict = new ConcurrentDictionary<int, string>();
        dict[1] = "orange"; // Direct assignment
        dict.TryAdd(2, "banana"); // Returns false if key '2' already exists
        Console.WriteLine("Concurrent Dictionary:" + String.Join(", ", dict));

        // 2. FIFO queue //
        var queue = new ConcurrentQueue<int>();
        queue.Enqueue(1);
        queue.Enqueue(2);
        queue.TryDequeue(out int queue_result);
        Console.WriteLine("Concurrent Queue:" + String.Join(", ", queue));

        // 3. LIFO stack //
        var stack = new ConcurrentStack<int>();
        stack.Push(1);
        stack.Push(2);
        stack.TryPop(out int stack_result);
        Console.WriteLine("Concurrent Stack:" + String.Join(", ", stack));

        // 4. Unordered collection // Last in first out (similar to stack)
        var bag = new ConcurrentBag<int>();
        bag.Add(1);
        bag.Add(2);
        bag.TryTake(out int bag_result);
        Console.WriteLine("Concurrent Bag:" + String.Join(", ", bag));

        // 5. Producer-consumer queue // First in First out
        var blockingQueue = new BlockingCollection<int>();
        blockingQueue.Add(1);
        blockingQueue.Add(2);
        blockingQueue.TryTake(out int blockingQueue_result);
        Console.WriteLine("Blocking Collection:" + String.Join(", ", blockingQueue));
    }

    static void task2()
    {
        Task task1 = Task.Run(() => Console.WriteLine("Task 1 executing " +
        Thread.GetCurrentProcessorId()));
        Task task2 = Task.Run(() => Console.WriteLine("Task 2 executing " +
        Thread.GetCurrentProcessorId()));
        Task.WaitAll(task1, task2);
        Console.WriteLine("All tasks completed.");
        // This will show which logical processor is executing the task
        // Parallelism is when multiple task are executed at the same time
        // Concurrency is when multiple task are managed at the same time 
        // It depend on which manufacturer that made the processor (AMD or Intel)
    }

    static void task3()
    {
        [DllImport("kernel32.dll")]
        static extern IntPtr GetCurrentThread();
        [DllImport("kernel32.dll")]
        static extern IntPtr SetThreadAffinityMask(IntPtr hThread, IntPtr dwThreadAffinityMask);
        Thread thread1 = new Thread(() =>
        {
            IntPtr threadHandle = GetCurrentThread();
            SetThreadAffinityMask(threadHandle, (IntPtr)1); // Core ID is 0
            Console.WriteLine("Thread 1 executing on Core: " + Thread.GetCurrentProcessorId());
        });
        Thread thread2 = new Thread(() =>
        {
            IntPtr threadHandle = GetCurrentThread();
            SetThreadAffinityMask(threadHandle, (IntPtr)4); // Core ID is 2
            Console.WriteLine("Thread 2 executing on Core: " + Thread.GetCurrentProcessorId());
        });
        // all the core is based on the binary number
        // 1 = 001 (core 0)
        // 2 = 010 (core 1)
        // 3 = 011 (core 2)
        // 4 = 100 (core 3)
        // if assign beyond the range, like total 10 core, but you assign 10th core or below the range, it will automatically assign to the available core
        // if assign value like 011 (number 3), so it will assign to core 0 and core 1 
        // recommend to use average range of core assgin, like core 0 to core 3, core 4, but not core 8. 
        thread1.Start();
        thread2.Start();
        thread1.Join();
        thread2.Join();
        Console.WriteLine("All threads completed.");
    }

    public static async void Execute_Async()
    {
        Console.WriteLine("Starting...");
        Console.WriteLine("Task 1 completed on core " + Thread.GetCurrentProcessorId());
        Console.WriteLine("Task 2 completed on core " + Thread.GetCurrentProcessorId());
        await Task.Delay(3000); //asynchronous
        Console.WriteLine("Task 1 completed on core " + Thread.GetCurrentProcessorId());
        Console.WriteLine("Task 2 completed on core " + Thread.GetCurrentProcessorId());
        Console.WriteLine("RunAsync finished.");
    }

}