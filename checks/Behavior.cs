using System;

static class Program
{
    static void Check(bool ok, string test)
    {
        if (!ok) throw new Exception(test);
    }
    static void Main()
    {
#if UI
        var a = new UiState();
        Check(a.Rows == 0 && a.Listeners == 0 && a.Click() == 0, "initial");
        a.Close();
        for (int i = 0; i < 20; i++)
        {
            a.Open();
            Check(a.Rows == 3 && a.Listeners == 1, "open");
            Check(a.Click() == 1 && a.Rows == 3 && a.Listeners == 1, "click");
        }
        a.Close(); a.Close();
        Check(a.Rows == 0 && a.Listeners == 0 && a.Click() == 0, "close");
        a.Open();
        Check(a.Rows == 3 && a.Listeners == 1, "reopen");
        var b = new UiState();
        Check(b.Rows == 0 && b.Listeners == 0 && a.Rows == 3, "independence");
#else
        var a = new Sequencer();
        Check(a.Tick() == 0 && a.Tick() == 0, "initial");
        a.Start();
        int[] expected = {2, 0, 1};
        for (int i = 0; i < 30; i++)
            Check(a.Tick() == expected[i % 3], "cycle");
        a.Tick(); a.Start();
        Check(a.Tick() == 2 && a.Tick() == 0, "restart");
        a.Stop(); a.Stop();
        Check(a.Tick() == 0 && a.Tick() == 0, "stop");
        a.Start();
        Check(a.Tick() == 2 && a.Tick() == 0 && a.Tick() == 1, "resume");
        var b = new Sequencer();
        Check(b.Tick() == 0 && a.Tick() == 2, "independence");
#endif
        Console.WriteLine("Behavior checks passed.");
    }
}
