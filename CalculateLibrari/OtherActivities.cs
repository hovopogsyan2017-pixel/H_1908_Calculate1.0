using static System.Diagnostics.Activity;

namespace CalculateLybrari;

public readonly struct OtherActivities
{

    public static int RemoveTheEntirePart(ref int numerator, int denominator)
    {
        if (denominator == 0)
            throw new DivideByZeroException();
        if (denominator > numerator)
            throw new ArgumentException("The denominator is greater than " +
                "the numerator; therefore, it is 0.");

        int entirePart = numerator / denominator;
        numerator = numerator % denominator;
        return entirePart;
    }
    public static Fraction Reduction(Fraction fraction)
    {
        int numerator = fraction.Numerator;
        int denominator = fraction.Denominator;

        int big;
        int small;
        if (numerator < denominator)
        {
            small = numerator;
            big = denominator;
        }
        else
        {
            small = denominator;
            big = numerator;
        }

        int divisior = 1;
        for (int i = 1; i <= small; i++)
        {
            if (small % i == 0 && big % i == 0)
                divisior = i;
        }
        return new Fraction(numerator / divisior, denominator / divisior);
    }

    public static int SeneralStatement(int denominator_1, int denominator_2)
    {
        if (denominator_1 == denominator_2)
        
            return denominator_1;
        
        int small;
        int big;
        if (denominator_1 > denominator_2)
        {
            small = denominator_2;
            big = denominator_1;
        }
        else
        {
            small = denominator_1;
            big = denominator_2;
        }
        while (big % small != 0)
            big++;

        int denominator = big;
        return denominator;
    }
}

