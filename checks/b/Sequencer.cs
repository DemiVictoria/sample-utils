public sealed class Sequencer
{
    private bool _isPlaying;
    private int _index;
    private readonly int[] _sequence = { 2, 0, 1 };

    public void Start()
    {
        _isPlaying = true;
        _index = 0;
    }

    public void Stop()
    {
        _isPlaying = false;
        _index = 0;
    }

    public int Tick()
    {
        if (!_isPlaying)
        {
            return 0;
        }

        int currentNote = _sequence[_index];
        _index = (_index + 1) % _sequence.Length;
        return currentNote;
    }
}