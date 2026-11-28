public sealed class UiState
{
    public int Rows { get; private set; }
    public int Listeners { get; private set; }

    public UiState()
    {
        Rows = 0;
        Listeners = 0;
    }

    public void Open()
    {
        Rows = 3;
        Listeners = 1;
    }

    public void Close()
    {
        Rows = 0;
        Listeners = 0;
    }

    public int Click()
    {
        return Listeners;
    }
}