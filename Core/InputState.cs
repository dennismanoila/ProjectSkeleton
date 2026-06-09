namespace TheAdventure;

public sealed class InputState
{
    private readonly bool[] _current = new bool[(int)KeyCode.Count];
    private readonly bool[] _previous = new bool[(int)KeyCode.Count];

    public void Sync(ReadOnlySpan<byte> sdlKeys)
    {
        Array.Copy(_current, _previous, _current.Length);
        for (int i = 0; i < _current.Length && i < sdlKeys.Length; i++)
            _current[i] = sdlKeys[i] != 0;
    }

    public bool IsDown(KeyCode key) => _current[(int)key];
    public bool JustPressed(KeyCode key) => _current[(int)key] && !_previous[(int)key];
}
