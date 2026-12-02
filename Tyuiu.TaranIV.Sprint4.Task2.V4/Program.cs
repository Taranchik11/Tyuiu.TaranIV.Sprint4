using Tyuiu.TaranIV.Sprint4.Task2.V4.Lib;

Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Одномерные массивы (генератор случайных чисел)                    *");
Console.WriteLine("* Задание #4.2                                                            *");
Console.WriteLine("* Вариант #4                                                              *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Подсчитать сумму нечетных элементов массива.                            *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();

Random rnd = new Random();

int len;
Console.WriteLine("Введите количество элементов массива");
len = Convert.ToInt32(Console.ReadLine());

int[] numsArray = new int[len];

for (int i = 0; i <= len - 1; i++) 
{
    numsArray[i] = rnd.Next(2, 9);
}

Console.WriteLine();
Console.WriteLine("Массив: ");

for (int i = 0; i < len; i++) 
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

