using Tyuiu.TaranIV.Sprint4.Task0.V12.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task0.V12.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[] arr = { 4, 6, 2, 8, 4, 5, 6, 9, 8, 7 };
            int res = ds.GetMultEvenArrEl(arr);
            int wait = 73728;
            Assert.AreEqual(wait, res);
        }
    }
}
