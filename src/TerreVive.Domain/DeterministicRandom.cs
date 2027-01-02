namespace TerreVive.Domain;

// SplitMix64: explicit 64-bit state, independent of framework Random internals.
public sealed class DeterministicRandom
{
    public ulong State { get; private set; }
    public DeterministicRandom(int seed) => State = unchecked((ulong)(long)seed);
    private DeterministicRandom(ulong state) => State = state;
    public static DeterministicRandom Restore(ulong state) => new(state);
    private ulong Next64()
    {
        unchecked
        {
            ulong z = State += 0x9E3779B97F4A7C15UL;
            z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
            z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
            return z ^ (z >> 31);
        }
    }
    public int Next(int maximum) => Next(0,maximum);
    public int Next(int minimum,int maximum)
    {
        if (maximum < minimum) throw new ArgumentOutOfRangeException(nameof(maximum));
        if (maximum == minimum) return minimum;
        ulong bound = (ulong)((long)maximum-minimum);
        ulong threshold = unchecked(0UL-bound)%bound;
        ulong draw;
        do { draw = Next64(); } while (draw < threshold);
        return (int)(minimum+(long)(draw%bound));
    }
}
