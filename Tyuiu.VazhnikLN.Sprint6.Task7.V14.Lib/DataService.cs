using System.Data;
using System.Linq.Expressions;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VazhnikLN.Sprint6.Task7.V14.Lib
{
    public class DataService : ISprint6Task7V14
    {
        public int[,] GetMatrix(string path)
        {
            int rows = 0;
            int cols = 0;
            string[] lines = File.ReadAllLines(path);
            using (StreamReader sr = new StreamReader(path))
            {
                string line;
                while ((line = sr.ReadLine()) != null)
                {
                    rows++;
                }
            }
            string[] mass = lines[0].Replace(";", " ").Split(" ");
            cols = mass.Length;
            int[,] matrix = new int[rows, cols];
            for (int i = 0; i < rows ; i++)
            {
                string[] parts = lines[i].Replace(";", " ").Split(" ");
                for (int j = 0; j < cols ; j++)
                {
                    matrix[i, j] = Convert.ToInt16(parts[j]);
                }
            }
            for (int i = 1; i <= 1; i++)
            {
                for (int j = 0; j < cols; j++)
                {
                    if (matrix[i, j] % 2 == 0)
                    {
                        matrix[i, j] = 44;
                    }
                }
            }
            return matrix;
        }
    }
}
