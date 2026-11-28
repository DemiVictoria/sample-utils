public sealed class Sequencer
{
    private bool _playing = false;
    private int _step = 0;
    private readonly int[] _sequence = { 2, 0, 1 };

    public void Start()
    {
        _playing = true;
        _step = 0;
    }

    public void Stop()
    {
        _playing = false;
        _step = 0;
    }

    public int Tick()
    {
        if (!_playing)
        {
            return 0;
        }

        int noteCount = _sequence[_step];
        _step = (_step + 1) % _sequence.Length;
        return noteCount;
    }
}
