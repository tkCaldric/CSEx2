namespace Training.Codes.ItemA;

public class GeneralMethods
{
    public void RaisePowerTwo()
    {
        float two = 2;
        float raise = 2;
        for(float counter = 2; counter < 11; counter++)
        {
            raise = raise*two;
            Console.WriteLine("{0} ", raise);
        }
    }

    public void SendAlarm(int amtLines)
    {
        for(int counter = 0; counter < amtLines; counter++)
        {
            Console.WriteLine("Alarm!");
        }

    }

    public void SumUp100(out int sum)
    {
        int sumdev = 0;
        for(int counter = 100; counter > 0; counter--)
        {
            sumdev = sumdev + counter;
        }
        sum = sumdev;
        
    }

    public int SumUpRange(ref int firstNum, ref int secondNum)
    {
        int sum = firstNum + secondNum;
        if(firstNum > secondNum)
        {
            return -1;
        }
        else
        {
            return sum;
        }
            
    }

    public void ChooseMaxOfTwo(int num1, int num2, out int larger)
    {
        larger = (num1 > num2) ? num1 : num2;
    }

    public bool PickLargerOfTwo(in double num1, in double num2)
    {
        if(num1 > num2)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool EvenlyDivisible(int num1 = 0, int num2 = 0)
    {
        if(num1%num2 == 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
}