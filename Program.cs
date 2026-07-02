using System;

Fraction f1 = new Fraction(5, 2500);
Fraction f2 = new Fraction(-3, 7500);

Console.WriteLine(f1);
Console.WriteLine(f2);
Console.WriteLine(f1 + f2);
Console.WriteLine(f1 - f2);
Console.WriteLine(f1 * f2);
Console.WriteLine(f1 > f2);
Console.WriteLine(f1 == f2);

class Fraction
{
    public long Integer { get; set; }
    public ushort FractionPart { get; set; }
    
    public Fraction(long integer, ushort fractionPart)
    {
        Integer = integer;
        FractionPart = fractionPart;
    }
    
    public override string ToString()
    {
        return Integer + "." + FractionPart;
    }
    
    public static Fraction operator +(Fraction x, Fraction y)
    {
        long intResult = x.Integer + y.Integer;
        uint fracSum = (uint)x.FractionPart + y.FractionPart;
        if (fracSum >= 10000)
        {
            intResult++;
            fracSum -= 10000;
        }
        return new Fraction(intResult, (ushort)fracSum);
    }
    
    public static Fraction operator -(Fraction x, Fraction y)
    {
        long intResult = x.Integer - y.Integer;
        if (x.FractionPart >= y.FractionPart)
        {
            return new Fraction(intResult, (ushort)(x.FractionPart - y.FractionPart));
        }
        else
        {
            return new Fraction(intResult - 1, (ushort)(x.FractionPart + 10000 - y.FractionPart));
        }
    }
    
    public static Fraction operator *(Fraction x, Fraction y)
    {
        uint xFull = (uint)(x.Integer * 10000 + x.FractionPart);
        uint yFull = (uint)(y.Integer * 10000 + y.FractionPart);
        uint total = xFull * yFull;
        long intResult = (long)(total / 100000000);
        ushort fracResult = (ushort)((total % 100000000) / 10000);
        return new Fraction(intResult, fracResult);
    }
    
    public static bool operator ==(Fraction x, Fraction y)
    {
        return x.Integer == y.Integer && x.FractionPart == y.FractionPart;
    }
    
    public static bool operator !=(Fraction x, Fraction y)
    {
        return !(x == y);
    }
    
    public static bool operator <(Fraction x, Fraction y)
    {
        if (x.Integer != y.Integer) return x.Integer < y.Integer;
        return x.FractionPart < y.FractionPart;
    }
    
    public static bool operator >(Fraction x, Fraction y)
    {
        return y < x;
    }
}
