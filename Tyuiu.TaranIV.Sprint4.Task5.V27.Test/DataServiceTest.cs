using Tyuiu.TaranIV.Sprint4.Task5.V27.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task5.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[,] arr = new int[5, 5] {{-1, 3, -3, 4, 3},
                                       {4, 7, 4, -4, 2},
                                       {5, -5, 3, 4, 6},
                                       {5, -2, 7, 6, 5},
                                       {6, 3, 5, 7, 0}};

            int wait = 5;

            int res = ds.Calculate(arr);

            Assert.AreEqual(wait, res);
        }
    }
}
