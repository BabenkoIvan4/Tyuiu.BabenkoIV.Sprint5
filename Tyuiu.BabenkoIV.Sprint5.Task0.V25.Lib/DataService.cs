using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task0.V25.Lib
{
    public class DataService : ISprint5Task0V25
    {
        public string SaveToFileTextData(int x)
        {
            // 1. Вычисляем значение выражения: y = (3 * x^4 + 1) / x^3
            double numerator = 3 * Math.Pow(x, 4) + 1;
            double denominator = Math.Pow(x, 3);
            double result = numerator / denominator;

            // 2. Округляем до 3 знаков после запятой и форматируем в строку
            // Формат "F3" гарантирует ровно 3 знака после запятой (например, 9.037 или 10.000)
            string resultString = result.ToString("F3");

            // 3. Формируем путь к файлу в временной директории
            string fileName = "OutPutFileTask0.txt";
            string tempDirectory = Path.GetTempPath();
            string fullPath = Path.Combine(tempDirectory, fileName);

            // 4. Сохраняем результат в текстовый файл
            File.WriteAllText(fullPath, resultString);

            // 5. Выводим результат на консоль
            Console.WriteLine(resultString);

            // 6. Возвращаем строку (так как метод возвращает string)
            return resultString;
        }
    }
}
