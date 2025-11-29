namespace Calculator
{
    internal class CheckData
    {
        public static int CheckDataToInt(string num1, out string message)
        {
            try
            {
                message = "Your result is: ";
                return int.Parse(num1);
            }
            catch (Exception ex)
            {
                message = ex.Message;
                return 0;
            }
        }
    }
}
