using System.Text;
using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task3.V17.Lib
{
    public class DataService : ISprint5Task3V17
    {
        public string SaveToFileTextData(int x)
        {
            // 1. Формируем путь к файлу во временной папке
            string path = Path.Combine(Path.GetTempPath(), "OutPutFileTask3.bin");

            // 2. Вычисляем значение выражения F(x) и округляем до 3 знаков
            double y = 2.4 * Math.Pow(x, 3) + 0.4 * Math.Pow(x, 2) - 1.4 * x + 4.1;
            y = Math.Round(y, 3);

            // 3. Записываем результат в бинарный файл
            using (BinaryWriter writer = new BinaryWriter(File.Open(path, FileMode.Create), Encoding.UTF8))
            {
                writer.Write(BitConverter.GetBytes(y));
            }

            // 4. Возвращаем путь к созданному файлу
            return path;
        }
    }
}
