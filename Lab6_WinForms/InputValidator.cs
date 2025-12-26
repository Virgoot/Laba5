namespace Lab6_WinForms
{
    public class InputValidator
    {
        public bool IsValidDouble(string input, out double result)
        {
            return double.TryParse(input, out result);
        }

        public bool IsValidInt(string input, out int result)
        {
            return int.TryParse(input, out result);
        }
    }
}
