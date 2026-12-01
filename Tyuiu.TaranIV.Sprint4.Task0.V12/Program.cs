using Tyuiu.TaranIV.Sprint4.Task0.V12.Lib;


Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Одномерные массивы (статический ввод)                             *");
Console.WriteLine("* Задание #4.0                                                            *");
Console.WriteLine("* Вариант #12                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Подсчитать произведение четных элементов массива.                       *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();
int[] arr = { 4, 6, 2, 8, 4, 5, 6, 9, 8, 7 };
int result = ds.GetMultEvenArrEl(arr);

Console.WriteLine($"Исходный массив: ");
for (int i = 0; i < arr.Length; i++) 
{ 
    Console.WriteLine(arr[i]);
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine($"Произведение всех четных элементов массива: {result}");