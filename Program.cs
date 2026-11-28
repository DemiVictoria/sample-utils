using System;

static class Program
{
    static int Clamp(int value, int min, int max) => Math.Min(Math.Max(value, min), max);

    static void Main()
    {
        if (Clamp(-1, 0, 10) != 0 || Clamp(5, 0, 10) != 5 || Clamp(11, 0, 10) != 10)
            throw new Exception("Clamp smoke test failed.");
        Console.WriteLine("Smoke test passed.");
    }
}
