using tyuiu.cources.programming.interfaces.Sprint5;
namespace Tyuiu.BabenkoIV.Sprint5.Task2.V2.Lib
{
    public class DataService : ISprint5Task2V2
    {
        public string SaveToFileTextData(int[,] matrix)
        {
            List<string> rows = new List<string>();

            int rowCount = matrix.GetLength(0);
            int colCount = matrix.GetLength(1);

            for (int i = 0; i < rowCount; i++)
            {
                List<string> currentRowElements = new List<string>();

                for (int j = 0; j < colCount; j++)
                {
                    // Логика замены: если элемент > 0, пишем "1", иначе (отрицательные и 0) пишем "0"
                    if (matrix[i, j] > 0)
                    {
                        currentRowElements.Add("1");
                    }
                    else
                    {
                        currentRowElements.Add("0");
                    }
                }

                // Склеиваем элементы строки через запятую (формат CSV)
                rows.Add(string.Join(",", currentRowElements));
            }

            // Склеиваем все строки через перенос строки и возвращаем результат
            return string.Join("\n", rows);
        }
    }
}
