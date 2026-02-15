namespace Training.Codes.ItemD;

public class Fraction
{
    public int num;
    public int den;

    public void PrintRational()
    {
        Console.WriteLine("{0}/{1}", num, den);
    }

    public void Add(ref Fraction summand)
    {
        summand.num = summand.num*den + summand.den*num;
        summand.den = summand.den * den;
    }

    public void Multiply(ref Fraction factor)
    {
        factor.num = factor.num * num;
        factor.den = factor.den * den;


    }

    public bool GreaterEqual(Fraction comp)
    {
        if(num * comp.den >= comp.num * den)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
}