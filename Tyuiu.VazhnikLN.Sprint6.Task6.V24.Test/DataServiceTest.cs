using Tyuiu.VazhnikLN.Sprint6.Task6.V24.Lib;
namespace Tyuiu.VazhnikLN.Sprint6.Task6.V24.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void TestMethod1()
        {
            DataService ds = new DataService();
            string path = Path.Combine("C:", "DataSprint6", "InPutDataFileTask6V24.txt");
            string res = ds.CollectTextFromFile(path);
            string wait = "EovFJ Vud RgdW KwQBrOM Ewyq ";
            Assert.AreEqual(wait, res);

        }
    }
}
