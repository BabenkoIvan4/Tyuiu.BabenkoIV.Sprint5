using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task3.V17.Lib
{
    public class DataService : ISprint5Task3V17
    {
        public string SaveToFileTextData(int x)
        {
            double result = 2.4 * Math.Pow(x, 3) + 0.4 * Math.Pow(x, 2) - 1.4 * x + 4.1;
            result = Math.Round(result, 3);

            return result.ToString();
        }
    }
}
