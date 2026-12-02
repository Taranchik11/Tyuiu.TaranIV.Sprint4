using Tyuiu.TaranIV.Sprint4.Task1.V19.Lib;

Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Одномерные массивы (ввод с клавиатуры)                            *");
Console.WriteLine("* Задание #4.1                                                            *");
Console.WriteLine("* Вариант #19                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Подсчитать сумму четных элементов массива.                              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");


DataService ds  = new DataService();

int len;
Console.WriteLine("Введите количество элементов массива");
len = Convert.ToInt32(Console.ReadLine());

int[] numsArray = new int[len];

for (int i = 0; i <= len - 1; i++) 
{
    Console.WriteLine("Введите значение " + i + " элемент массива: ");
    numsArray[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine();
Console.WriteLine("Массив: ");

for (int i = 0; i <= len - 1; i++) 
{
    Console.WriteLine(numsArray[i] + "\t");
}
Console.WriteLine();
Console.WriteLine();

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine();

int res = ds.Calculate(numsArray);

Console.WriteLine(res);
Console.ReadKey();
