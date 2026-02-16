using System;

namespace SampleApp;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("🚀 Hello from your .NET Dev Container!");
        Console.WriteLine($"Running on: {GetOSDescription()}");
        Console.WriteLine($".NET Version: {Environment.Version}");
        Console.WriteLine($"Current Directory: {Environment.CurrentDirectory}");
        
        // Example: Working with collections
        var languages = new List<string> { "C#", "F#", "VB.NET" };
        Console.WriteLine("\n.NET Languages:");
        languages.ForEach(lang => Console.WriteLine($"  - {lang}"));
        
        // Example: LINQ
        var numbers = Enumerable.Range(1, 10);
        var evenNumbers = numbers.Where(n => n % 2 == 0);
        Console.WriteLine($"\nEven numbers from 1-10: {string.Join(", ", evenNumbers)}");
        
        // Example: Async/Await
        Console.WriteLine("\n⏳ Running async task...");
        SimulateAsyncWork().Wait();
        Console.WriteLine("✅ Done!");
    }
    
    static string GetOSDescription()
    {
        return System.Runtime.InteropServices.RuntimeInformation.OSDescription;
    }
    
    static async Task SimulateAsyncWork()
    {
        await Task.Delay(1000);
        Console.WriteLine("   Async task completed!");
    }
}
