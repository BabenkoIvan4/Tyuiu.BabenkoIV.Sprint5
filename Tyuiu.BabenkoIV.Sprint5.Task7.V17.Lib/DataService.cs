using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task7.V17.Lib
{
    public class DataService : ISprint5Task7V17
    {
        public string LoadDataAndSave(string path)
        {
            // Читаем текст из файла по переданному пути
            string data = File.ReadAllText(path);

            // Удаляем все удвоенные буквы "нн"
            string result = data.Replace("нн", "").Trim();

            // Возвращаем обработанный результат
            return result;
        }
    }
}
