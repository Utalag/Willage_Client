namespace Willage.Koncepty.Hra;

/// <summary>Jednoduchý deterministický generátor (splitmix32). Nezávisí na <c>System.Random</c>.</summary>
public struct VegetaceRng
{
    uint _s;

    public VegetaceRng(int seed)
    {
        _s = unchecked((uint)seed);
        if (_s == 0) _s = 0xA341316Cu;
    }

    public uint NextU()
    {
        unchecked
        {
            _s += 0x9E3779B9u;
            uint z = _s;
            z = (z ^ (z >> 16)) * 0x85EBCA6Bu;
            z = (z ^ (z >> 13)) * 0xC2B2AE35u;
            return z ^ (z >> 16);
        }
    }

    public float Next01() => (NextU() & 0xFFFFFF) / 16777216f;

    public float Rozsah(float a, float b) => a + Next01() * (b - a);

    public int RozsahInt(int a, int bVcetne)
    {
        if (bVcetne < a) (a, bVcetne) = (bVcetne, a);
        uint n = (uint)(bVcetne - a + 1);
        return a + (int)(NextU() % n);
    }
}
