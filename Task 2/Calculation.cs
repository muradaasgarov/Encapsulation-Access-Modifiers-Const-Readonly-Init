namespace Task_2_Practice
{
    public class Calculation
    {
        public double Calculator(double number1, double number2, string operation)

        {
            if (operation == "+")
            {
                return number1 + number2;

            }
            if (operation == "-")

            {
                return number1 - number2;
            }


            if (operation == "*")

            {
                return number1 * number2;
            }


            if (operation == "/")

            {
                return number1 / number2;
            }

            return 0;

        }
            
        }
           
    }



