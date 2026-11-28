using System;

static class Program
{
    static void Check(bool ok, string name) { if (!ok) throw new Exception(name); }
    static void Main()
    {
        var a = new Inventory();
        Check(a.Save() == "0,0,0", "initial");
        Check(a.Add(0, 99) && !a.Add(0, 1), "upper bound");
        Check(!a.Add(0, int.MaxValue) && !a.Add(0, int.MinValue), "overflow");
        Check(!a.Remove(0, 100) && a.Remove(0, 99), "lower bound");
        Check(!a.Add(-1, 1) && !a.Remove(3, 1) && !a.Add(0, 0) && !a.Remove(0, -1), "invalid");
        bool threw = false;
        try { a.Count(3); } catch (ArgumentOutOfRangeException) { threw = true; }
        Check(threw, "invalid index");
        Check(a.Load("99,0,12") && a.Save() == "99,0,12", "load");
        foreach (string invalid in new string[] { null, "", "1,2", "1,2,3,4", "01,2,3", "1,-2,3", "1,2,100", "1, 2,3", "1,2,+3", "1,2,3\n" })
            Check(!a.Load(invalid) && a.Save() == "99,0,12", "atomic invalid load");
        var b = new Inventory();
        Check(b.Save() == "0,0,0" && b.Load(a.Save()), "independence/roundtrip");
        Check(b.Remove(0, 1) && a.Count(0) == 99, "independence after load");
        var rnd = new Random(91);
        var expected = new int[3];
        var state = new Inventory();
        for (int i = 0; i < 10000; i++)
        {
            int k = rnd.Next(3), q = rnd.Next(1, 110);
            bool add = rnd.Next(2) == 0;
            bool ok = add ? q <= 99 - expected[k] : q <= expected[k];
            Check((add ? state.Add(k, q) : state.Remove(k, q)) == ok, "random operation");
            if (ok) expected[k] += add ? q : -q;
            for (int j = 0; j < 3; j++) Check(state.Count(j) == expected[j], "random state");
            if (i % 100 == 0)
            {
                var clone = new Inventory();
                Check(clone.Load(state.Save()) && clone.Save() == state.Save(), "random roundtrip");
            }
        }
        Console.WriteLine("Inventory reference checks passed: 10000 operations.");
    }
}
