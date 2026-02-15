namespace Training.Codes.ItemC
{
    public class Translator
    {
        public void Translate()
        {
            int twoDigit=0;
            int digit1;
            int digit2;
            Console.WriteLine("Enter a 2 digit number: ");
            twoDigit = Convert.ToInt32(Console.ReadLine());

            digit1 = twoDigit/10;
            digit2 = twoDigit%10;
            

                switch (digit1)
            {
                default:
                    Console.Write("Invalid Number");
                    break;

                case 9:
                    Console.Write("Ninety-");
                    break;
                
                case 8:
                    Console.Write("Eighty-");
                    break;
                
                case 7:
                    Console.Write("Seventy-");
                    break;

                case 6:
                    Console.Write("Sixty-");
                    break;

                case 5:
                    Console.Write("Fifty-");
                    break;
                
                case 4:
                    Console.Write("Forty-");
                    break;
                
                case 3:
                    Console.Write("Thirty-");
                    break;
                
                case 2:
                    Console.Write("Twenty-");
                    break;

                case 1:
                    switch (twoDigit)
                    {
                        case 19:
                            Console.WriteLine("Nineteen");
                            return;
                        case 18:
                            Console.WriteLine("Eighteen");
                            return;
                        case 17:
                            Console.WriteLine("Seventeen");
                            return;
                        case 16:
                            Console.WriteLine("Sixteen");
                            return;
                        case 15:
                            Console.WriteLine("Fifteen");
                            return;
                        case 14:
                            Console.WriteLine("Fourteen");
                            return;
                        case 13:
                            Console.WriteLine("Thirteen");
                            return;
                        case 12:
                            Console.WriteLine("Twelve");
                            return;
                        case 11:
                            Console.WriteLine("Eleven");
                            return;
                        case 10:
                            Console.WriteLine("Ten");
                            return;
                            
                        
                    }
                    break;
                
                
            }

            switch (digit2)
            {
                case 1:
                    Console.Write("one");
                    break;
                case 2:
                    Console.Write("two");
                    break;
                case 3:
                    Console.Write("three");
                    break;
                case 4:
                    Console.Write("four");
                    break;
                case 5:
                    Console.Write("five");
                    break;
                case 6:
                    Console.Write("six");
                    break;
                case 7:
                    Console.Write("seven");
                    break;
                case 8:
                    Console.Write("eight");
                    break;
                case 9:
                    Console.Write("nine");
                    break;
                
            }
        }
    }
}