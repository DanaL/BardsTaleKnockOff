// Some Other Tale - A computer RPG
// Written in 2026 by Dana Larose <ywg.dana@gmail.com>
//
// To the extent possible under law, the author(s) have dedicated all copyright
// and related and neighboring rights to this software to the public domain
// worldwide. This software is distributed without any warranty.
//
// You should have received a copy of the CC0 Public Domain Dedication along 
// with this software. If not, 
// see <http://creativecommons.org/publicdomain/zero/1.0/>.

// A translation of the xoshiro256** algorithm from
//   https://en.wikipedia.org/wiki/Xorshift

// The only reason I'm bothering implementing my own is because I want to 
// be able to serialize the internal state of the rng in save game files
// and restore it on load

namespace BardsTaleKnockOff;

public class Rng
{
  public int InitialSeed { get; init; }

  readonly ulong[] s = new ulong[4];

  public static Rng FromState(ulong[] state, int initialSeed) => new()
  {
    State = state, // the setter validates the array
    InitialSeed = initialSeed
  };

  protected Rng() { }

  public Rng(int seed)
  {
    InitialSeed = seed;

    // xoshiro's authors recommend expanding a small seed with SplitMix64.
    ulong x = (uint)seed;
    for (int i = 0; i < 4; i++)
      s[i] = SplitMix64(ref x);
  }

  static ulong SplitMix64(ref ulong x)
  {
    ulong z = x += 0x9E3779B97F4A7C15UL;
    z = (z ^ (z >> 30)) * 0xBF58476D1CE4E5B9UL;
    z = (z ^ (z >> 27)) * 0x94D049BB133111EBUL;
    return z ^ (z >> 31);
  }

  public ulong[] State
  {
    get => [.. s];
    set
    {
      if (value is not { Length: 4 })
        throw new ArgumentException("State must be exactly 4 values", nameof(value));
      if (value[0] == 0 && value[1] == 0 && value[2] == 0 && value[3] == 0)
        throw new ArgumentException("State must not be all zero", nameof(value));
      Array.Copy(value, s, 4);
    }
  }

  static ulong RotateLeft(ulong x, int k) => (x << k) | (x >> (64 - k));

  ulong _next()
  {
    ulong result = RotateLeft(s[1] * 5, 7) * 9;
    ulong t = s[1] << 17;

    s[2] ^= s[0];
    s[3] ^= s[1];
    s[1] ^= s[2];
    s[0] ^= s[3];

    s[2] ^= t;
    s[3] = RotateLeft(s[3], 45);

    return result;
  }

  public int Next() => (int)(_next() >> 33);

  // Matches System.Random: Next(0) is 0, negative values throw.
  public int Next(int maxValue)
  {
    ArgumentOutOfRangeException.ThrowIfNegative(maxValue);
    return maxValue == 0 ? 0 : (int)NextBounded((ulong)maxValue);
  }

  // Matches System.Random: min == max returns min, min > max throws.
  public int Next(int minValue, int maxValue)
  {
    if (minValue > maxValue)
      throw new ArgumentOutOfRangeException(nameof(minValue), "minValue must be <= maxValue");

    ulong range = (ulong)((long)maxValue - minValue);
    return range == 0 ? minValue : (int)(minValue + (long)NextBounded(range));
  }

  ulong NextBounded(ulong bound)
  {
    ulong threshold = unchecked(0UL - bound) % bound; // 2^64 % bound

    while (true)
    {
      ulong result = _next();
      if (result >= threshold)
        return result % bound;
    }
  }

  public double NextDouble()
  {
    // Get 53 random bits for the mantissa (standard double precision)
    ulong value = _next() >> 11;

    return value * (1.0 / (1UL << 53));
  }
}
