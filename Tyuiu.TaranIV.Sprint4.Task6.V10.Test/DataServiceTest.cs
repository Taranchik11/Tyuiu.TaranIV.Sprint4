using Tyuiu.TaranIV.Sprint4.Task6.V10.Lib;

namespace Tyuiu.TaranIV.Sprint4.Task6.V10.Test
{
    [TestClass]
    public sealed class DataServiceTest
    {
        [TestMethod]
        public void ValidCalc()
        {
            DataService ds = new DataService();

            string[] arr = new string[] { "Театр", "Кино", "Музей", "Парк", "Зоопарк", "Концерт", "Выставка" };

            string[] wait = new string[] { "Театр", "Кино", "Музей", "Парк" };

            string[] res = ds.Calculate(arr);

            CollectionAssert.AreEqual(wait, res);
        }
    }
}
