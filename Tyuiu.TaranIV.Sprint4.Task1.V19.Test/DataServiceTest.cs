using Tyuiu.TaranIV.Sprint4.Task1.V19.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task1.V19.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalculate()
        {
            DataService ds = new DataService();
            int[] array = { 6, 6, 9, 6, 9, 3, 8, 2, 9, 5, 7, 4 };

            int wait = 32;
            int res = ds.Calculate(array);

            Assert.AreEqual(wait, res);
        }
    }
}
