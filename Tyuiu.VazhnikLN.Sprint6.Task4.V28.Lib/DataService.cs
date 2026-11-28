using System.Transactions;
using tyuiu.cources.programming.interfaces.Sprint6;
namespace Tyuiu.VazhnikLN.Sprint6.Task4.V28.Lib
{
    public class DataService : ISprint6Task4V28
    {
        public double[] GetMassFunction(int startValue, int stopValue)
        {
            int len = stopValue - startValue + 1;
            double[] mass = new double[len];
            double f;
            int k = 0;
            for (int i = startValue; i <= stopValue; i++)
            {
                f = Math.Round((Math.Cos(2 * i) + (Math.Sin(i) / (i + 2.5)) + 2 * i), 2);
                if (i == -2.5)
                {
                    mass[k] = 0;
                    k++;
                }
                else
                {
                    mass[k] = f;
                    k++;
                }
            }
            return mass;
        }
    }
}
