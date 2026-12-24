using Tyuiu.TaranIV.Sprint6.Task0.V10.Lib;

namespace Tyuiu.TaranIV.Sprint6.Task0.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void validCalc()
        {
            DataService ds = new DataService();
            int x = 2;
            double wait = 37.560;
            double result = ds.Calculate(x);
            Assert.AreEqual(wait, result);
        }
    }
}
