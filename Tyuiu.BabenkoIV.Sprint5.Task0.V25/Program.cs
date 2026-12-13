using Tyuiu.BabenkoIV.Sprint5.Task0.V25.Lib;
namespace Tyuiu.BabenkoIV.Sprint5.Task0.V25
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataService ds = new DataService();
            int x = 3;
            string res = ds.SaveToFileTextData(x);
            Console.WriteLine(res);
        }
    }
}
