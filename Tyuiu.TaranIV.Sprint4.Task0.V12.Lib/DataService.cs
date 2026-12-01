using tyuiu.cources.programming.interfaces.Sprint4;

namespace Tyuiu.TaranIV.Sprint4.Task0.V12.Lib
{
    public class DataService : ISprint4Task0V12
    {
        public int GetMultEvenArrEl(int[] array)
        {
            int product = 1;

            for (int i = 0; i < array.Length; i++) 
            {
                if (array[i] % 2 == 0) 
                { 
                    product = product * array[i];
                }  
            }

            return product;
        }
    }
}
