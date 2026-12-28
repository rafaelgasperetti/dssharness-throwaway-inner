namespace Throwaway.Inner;

/// <summary>Keeps a number between two limits.</summary>
public static class Limits
{
    /// <summary>The number itself where it lies between the limits, else the limit it is past.</summary>
    public static int Clamp(int value, int low, int high)
    {
        if (value < low)
        {
            return low;
        }

        return value > high ? high : value;
    }
}
