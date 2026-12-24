using Core.Sim;

namespace Core.Tests;

public class SeededRandomTests
{
    [Fact]
    public void Same_seed_produces_same_sequence()
    {
        SeededRandom first = new(42);
        SeededRandom second = new(42);
        for (int i = 0; i < 100; i++)
        {
            Assert.Equal(first.NextInt(1000), second.NextInt(1000));
        }
    }

    [Fact]
    public void Different_seeds_produce_different_sequences()
    {
        SeededRandom first = new(1);
        SeededRandom second = new(2);
        bool anyDifferent = false;
        for (int i = 0; i < 100; i++)
        {
            if (first.NextInt(1_000_000) != second.NextInt(1_000_000))
            {
                anyDifferent = true;
            }
        }

        Assert.True(anyDifferent);
    }

    [Fact]
    public void Next_int_stays_in_range()
    {
        SeededRandom random = new(7);
        for (int i = 0; i < 100; i++)
        {
            Assert.InRange(random.NextInt(10), 0, 9);
        }
    }

    [Fact]
    public void Next_int_rejects_non_positive_max()
    {
        SeededRandom random = new(7);
        Assert.Throws<ArgumentOutOfRangeException>(() => random.NextInt(0));
    }
}