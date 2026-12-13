using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task1.V26.Lib
{
    public class DataService : ISprint5Task1V26
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            List<string> results = new List<string>();

            for (double x = startValue; x <= stopValue; x += 1)
            {
                double denominator = Math.Cos(x) + x;
                double result = 0;

                // Проверка на деление на ноль
                if (denominator != 0)
                {
                    result = (2 * x + 6) / denominator - 3;
                }

                // Округляем до 2 знаков, переводим в строку, меняем точку на запятую
                string formattedResult = Math.Round(result, 2).ToString().Replace(".", ",");

                results.Add(formattedResult);
            }

            // Склеиваем в одну строку через перенос (в конце переноса не будет)
            return string.Join("\n", results);
        }
    }
}
