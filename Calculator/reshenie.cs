using System;


namespace Calculator
{
    internal class reshenie
    {
        public int Action(string a, string b, string c, out string exmessage)
        {
            int num1 = CheckData.CheckDataToInt(a, out exmessage);
            int num2 = CheckData.CheckDataToInt(b, out exmessage);
            string range = c;
            int x = 0;
            switch (range)
            {
                case "+":
                 x = num1 + num2;
                break;
                case "-":
                 x= num1 - num2;
                break;
                case "*":
                x= num1 * num2;
                break;
                case "/":
                    if (num2 == 0)
                    {
                        return 0;
                    }
                    else
                    {
                        x = num1 / num2;
                    }
                break;
                default:
                    x = 0;
                    break;    
            }
            return x;
        }
    }
}
