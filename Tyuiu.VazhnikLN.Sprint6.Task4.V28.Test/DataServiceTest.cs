using Tyuiu.VazhnikLN.Sprint6.Task4.V28.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task4.V28.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            double[] wait = { 1, 1.82 };
            int x = 0;
            int y = 1;
            double[] res = ds.GetMassFunction(x, y);
            CollectionAssert.AreEqual(wait, res);
        }
    }
}
