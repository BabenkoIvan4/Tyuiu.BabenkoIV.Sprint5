using System.Globalization;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task5.V16.Lib
{
    public class DataService : ISprint5Task5V16
    {
        public double LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path);
            string[] parts = text.Split(new[] { ' ', '\r', '\n', '\t' }, StringSplitOptions.RemoveEmptyEntries);

            double max = double.MinValue;

            foreach (string part in parts)
            {
                double num = double.Parse(part.Replace(',', '.'), CultureInfo.InvariantCulture);

                if (num % 1 == 0 && num % 10 == 0 && num != 0)
                {
                    if (num > max)
                    {
                        max = num;
                    }
                }
            }

            return Math.Round(max, 3);
        }
    }
}
