public sealed class Sequencer {
    private bool running;
    private int index;
    private readonly int[] counts = { 2, 0, 1 };
    public void Start() { running = true; index = 0; }
    public void Stop() { running = false; index = 0; }
    public int Tick() { if (!running) return 0; int n = counts[index]; index = (index + 1) % counts.Length; return n; }
}
