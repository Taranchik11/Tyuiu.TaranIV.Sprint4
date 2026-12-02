using Tyuiu.TaranIV.Sprint4.Task3.V11.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task3.V11.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int[,] mas2 = new int[5, 5] { {8, 6, 9, 4, 5},
                                        {9, 4, 8, 5, 6},
                                        {9, 7, 9, 8, 4},
                                        {4, 6, 5, 7, 8},
                                        {6, 6, 7, 6, 4} };

            int wait = 10;

            int res = ds.Calculate(mas2);

            Assert.AreEqual(wait, res);
        }
    }
}
