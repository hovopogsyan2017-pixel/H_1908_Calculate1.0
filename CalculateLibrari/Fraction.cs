namespace CalculateLybrari;

public readonly struct Fraction
{
    private readonly int _numerator;
    private readonly int _denominator;
    public int Numerator => _numerator;
    public int Denominator => _denominator;
    public Fraction(int numerator, int denominator)
    {
        if (denominator == 0)
        { throw new DivideByZeroException(); }
        if (denominator < 0)
        {
            _numerator = -numerator;
            _denominator = denominator;
        }
        _numerator = numerator;
        _denominator = denominator;
    }


    public static Fraction operator +(Fraction a) => a;

    public static Fraction operator -(Fraction a) => 
        new Fraction(-a._numerator, a._denominator);

    public static Fraction operator +(Fraction a, Fraction b) 
    {
    int newDenominator= OtherActivities.SeneralStatement( a._denominator,b._denominator);
        return new Fraction((newDenominator / a._numerator) + (newDenominator / b._numerator), newDenominator);
    }
    public static Fraction operator -(Fraction a, Fraction b) => (a + (-b));

    public static Fraction operator *(Fraction a, Fraction b) =>
        new Fraction(a._numerator * b._numerator,
            a._denominator * b._denominator);

    public static Fraction operator /(Fraction a, Fraction b)
    {
        if (b._numerator == 0)
           throw new DivideByZeroException();
        else
      return new Fraction(a._numerator * b._denominator,
            a._denominator * b._numerator);
    }
}

