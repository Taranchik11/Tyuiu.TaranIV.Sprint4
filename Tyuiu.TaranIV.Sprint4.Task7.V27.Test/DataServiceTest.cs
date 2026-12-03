using Tyuiu.TaranIV.Sprint4.Task7.V27.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task7.V27.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            int n = 4;
            int m = 3;

            string str = "583197256891";
            int[,] mtrx = new int[n, m];
            int wait = 4;
            
            int res = ds.Calculate(n, m, str);

            Assert.AreEqual(wait, res);
        }
    }
}
