using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task1.V26.Lib
{
    public class DataService : ISprint5Task1V26
    {
        public string SaveToFileTextData(int startValue, int stopValue)
        {
            // 1. Формируем путь к файлу во временной папке
            string outputFile = "OutPutFileTask1.txt";
            string fullPath = Path.Combine(Path.GetTempPath(), outputFile);

            // Заголовок таблицы
            string tableResult = "|   x   |  f(x) |\n-----------------\n";

            // Очищаем файл перед записью (создаст его, если нет)
            File.WriteAllText(fullPath, "");

            // 2. Цикл табулирования (шаг равен 1)
            for (double x = startValue; x <= stopValue; x += 1)
            {
                // Вычисляем знаменатель
                double denominator = Math.Cos(x) + x;
                double result = 0;

                // 3. Проверка деления на ноль
                if (denominator != 0)
                {
                    // Сама формула: (2x + 6) / (cos(x) + x) - 3
                    result = (2 * x + 6) / denominator - 3;
                }
                else
                {
                    // При делении на ноль результат 0 (как сказано в задании)
                    result = 0;
                }

                // 4. Округление до двух знаков после запятой
                result = Math.Round(result, 2);

                // Формируем строку таблицы (выравнивание по правому краю)
                string row = $"| {x,5} | {result,5} |\n";

                // Добавляем строку в общую таблицу
                tableResult += row;

                // 5. Записываем строку в файл
                File.AppendAllText(fullPath, row);
            }

            // 6. Выводим результат на консоль
            Console.Write(tableResult);

            // Возвращаем таблицу как результат работы метода
            return tableResult;
        }
    }
}
