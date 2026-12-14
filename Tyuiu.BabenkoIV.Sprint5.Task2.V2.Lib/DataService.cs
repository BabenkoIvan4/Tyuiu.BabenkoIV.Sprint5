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
                    // Логика замены
                    if (matrix[i, j] > 0)
                    {
                        currentRowElements.Add("1");
                    }
                    else
                    {
                        currentRowElements.Add("0");
                    }
                }

                // ИЗМЕНЕНИЕ ЗДЕСЬ: Используем точку с запятой ';' вместо запятой ','
                rows.Add(string.Join(";", currentRowElements));
            }

            // Склеиваем все строки через перенос строки
            return string.Join("\n", rows);
        }
    }
}
