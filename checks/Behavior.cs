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
        var rng = new Random(2701);
        UiState[] states = { new UiState(), new UiState(), new UiState() };
        bool[] opened = new bool[3];
        for (int i = 0; i < 10000; i++)
        {
            int k = rng.Next(3);
            int op = rng.Next(3);
            if (op == 0) { states[k].Open(); opened[k] = true; }
            else if (op == 1) { states[k].Close(); opened[k] = false; }
            else Check(states[k].Click() == (opened[k] ? 1 : 0), "random click");
            for (int j = 0; j < 3; j++)
                Check(states[j].Rows == (opened[j] ? 3 : 0) &&
                    states[j].Listeners == (opened[j] ? 1 : 0), "random state");
        }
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
        var rng = new Random(2701);
        Sequencer[] states = { new Sequencer(), new Sequencer(), new Sequencer() };
        bool[] playing = new bool[3];
        int[] steps = new int[3];
        for (int i = 0; i < 10000; i++)
        {
            int k = rng.Next(3);
            int op = rng.Next(4);
            if (op == 0) { states[k].Start(); playing[k] = true; steps[k] = 0; }
            else if (op == 1) { states[k].Stop(); playing[k] = false; steps[k] = 0; }
            else {
                int want = playing[k] ? expected[steps[k]] : 0;
                Check(states[k].Tick() == want, "random tick");
                if (playing[k]) steps[k] = (steps[k] + 1) % 3;
            }
        }
#endif
        Console.WriteLine("Behavior checks passed.");
    }
}
