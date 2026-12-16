using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task3.V17.Lib
{
    public class DataService : ISprint5Task3V17
    {
        public string SaveToFileTextData(int x)
        {
            // 1. Вычисляем значение и округляем до 3 знаков
            double result = 2.4 * Math.Pow(x, 3) + 0.4 * Math.Pow(x, 2) - 1.4 * x + 4.1;
            result = Math.Round(result, 3);

            // 2. Формируем путь к бинарному файлу в системной папке Temp
            string outputFile = "OutPutFileTask3.bin";
            string fullPath = Path.Combine(Path.GetTempPath(), outputFile);

            // 3. Записываем число в бинарный файл
            // Используем FileMode.Create, чтобы файл перезаписывался и не дублировал данные при повторных запусках
            using (BinaryWriter writer = new BinaryWriter(File.Open(fullPath, FileMode.Create)))
            {
                writer.Write(result);
            }

            // 4. Читаем байты из файла и возвращаем их в виде Base64-строки (именно это проверяет тест)
            byte[] fileBytes = File.ReadAllBytes(fullPath);
            string base64Result = Convert.ToBase64String(fileBytes);

            return base64Result;
        }
    }
}
