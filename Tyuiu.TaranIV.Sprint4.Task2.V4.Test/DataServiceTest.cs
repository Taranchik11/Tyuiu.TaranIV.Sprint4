using Tyuiu.TaranIV.Sprint4.Task2.V4.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task2.V4.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void Valid()
        {
            DataService ds = new DataService();
            int[] arr = { 2, 3, 5, 4, 7, 9, 8, 4, 2, 7, 3, 9, 6 };

            int wait = 43;

            int res = ds.Calculate(arr);
            
            Assert.AreEqual(wait, res);
        }
    }
}
