using System.Security.Cryptography.X509Certificates;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VazhnikLN.Sprint6.Task5.V6.Lib
{
    public class DataService : ISprint6Task5V6
    {
        public int len = 0;
        public double[] LoadFromDataFile(string path)
        {
            using (StreamReader Reader = new StreamReader(path))
            {
                string line;
                while ((line = Reader.ReadLine()) != null)
                {
                    len++;
                }
            }
            double[] nums = new double[len];
            int i = 0;
            using (StreamReader Reader = new StreamReader(path))
            {
                string line;
                while ((line = Reader.ReadLine()) != null)
                {
                    nums[i] = Math.Round(Convert.ToDouble(line), 2);
                    i++;
                }
            }
            nums = nums.Where(x => x % 3 == 0).ToArray();
            return nums;
        }
    }
}
