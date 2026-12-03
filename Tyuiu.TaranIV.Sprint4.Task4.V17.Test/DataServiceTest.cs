using Tyuiu.TaranIV.Sprint4.Task4.V17.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task4.V17.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[,] arr = new int[5,5] {{2, 3, 2, 4, 3},
                                       {4, 7, 4, 2, 2},
                                       {5, 2, 3, 4, 6},
                                       {5, 2, 7, 6, 5},
                                       {6, 3, 5, 7, 7}};

            int wait = 46;

            int res = ds.Calculate(arr);

            Assert.AreEqual(wait, res);
        }

    }
}
