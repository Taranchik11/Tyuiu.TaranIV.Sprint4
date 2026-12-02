using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.TaranIV.Sprint4.Task1.V19.Lib
{
    public class DataService : ISprint4Task1V19
    {
        public int Calculate(int[] array)
        {
            int product = 0;

            for (int i = 0; i < array.Length; i++)
            {
                if (array[i] % 2 == 0)
                {
                    product = product + array[i];
                }
            }

            return product;
        }
    }
}
