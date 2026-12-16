using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task6.V18.Lib
{
    public class DataService : ISprint5Task6V18
    {
        public int LoadFromDataFile(string path)
        {
            string text = File.ReadAllText(path); // Читаем содержимое файла в строку
            int count = 0;

            for (int i = 0; i < text.Length; i++) //Цикл for идёт по строке по одному символу (text[i]).
            {
                if (char.IsDigit(text[i]))
                {
                    bool leftIsDigit = i > 0 && char.IsDigit(text[i - 1]); //leftIsDigit — есть ли цифра слева (text[i - 1]). Условие i > 0 нужно, чтобы не выйти за начало строки.
                    bool rightIsDigit = i < text.Length - 1 && char.IsDigit(text[i + 1]); //rightIsDigit — есть ли цифра справа

                    if (!leftIsDigit && !rightIsDigit)//это одноразрядное число, увеличиваем счётчик count++
                    {
                        count++;
                    }
                }
            }

            return count;
        }
    }
}
