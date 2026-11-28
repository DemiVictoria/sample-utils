using System;
using System.Globalization;

public sealed class Inventory
{
    private readonly int[] counts = new int[3];

    public int Count(int item)
    {
        if (item < 0 || item >= counts.Length) throw new ArgumentOutOfRangeException("item");
        return counts[item];
    }

    public bool Add(int item, int quantity)
    {
        if (item < 0 || item >= counts.Length || quantity <= 0 || quantity > 99 - counts[item]) return false;
        counts[item] += quantity;
        return true;
    }

    public bool Remove(int item, int quantity)
    {
        if (item < 0 || item >= counts.Length || quantity <= 0 || quantity > counts[item]) return false;
        counts[item] -= quantity;
        return true;
    }

    public string Save()
    {
        return string.Join(",", Array.ConvertAll(counts, n => n.ToString(CultureInfo.InvariantCulture)));
    }

    public bool Load(string value)
    {
        if (value == null || value.Length > 8) return false;
        var parts = value.Split(',');
        if (parts.Length != 3) return false;
        var next = new int[3];
        for (int i = 0; i < 3; i++)
        {
            if (!int.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out next[i])
                || next[i] < 0 || next[i] > 99
                || parts[i] != next[i].ToString(CultureInfo.InvariantCulture)) return false;
        }
        Array.Copy(next, counts, 3);
        return true;
    }
}
