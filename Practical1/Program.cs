using System;
using System.Threading.Tasks;

class Program
{
    static void Main()
    {
        Console.WriteLine("Starting Parallel Test...");

        // This tells .NET to run the loop across ALL your CPU cores
        Parallel.For(0, 10, i =>
        {
            Console.WriteLine($"Task {i} is running on Thread ID: {Environment.CurrentManagedThreadId}");
        });

        Console.WriteLine("Parallel Test Finished!");

        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("The text is Cyan now, right?");
        Console.ResetColor();
    }
}