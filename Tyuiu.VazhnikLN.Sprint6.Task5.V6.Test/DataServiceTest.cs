using Tyuiu.VazhnikLN.Sprint6.Task5.V6.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task5.V6.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask5V6.txt");
            double[] pad = ds.LoadFromDataFile(path);
            double[] wait = { -12 };
            CollectionAssert.AreEqual(wait, pad);
        }
    }
}
