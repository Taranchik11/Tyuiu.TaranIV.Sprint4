using Tyuiu.TaranIV.Sprint4.Task3.V11.Lib;

Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Двумерные массивы. (статический ввод)                             *");
Console.WriteLine("* Задание #4.3                                                            *");
Console.WriteLine("* Вариант #11                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Подсчитайте количество нечетных элементов во всем массиве.              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();

int[,] mas2 = new int[5, 5] { {8, 6, 9, 4, 5},
                                        {9, 4, 8, 5, 6},
                                        {9, 7, 9, 8, 4},
                                        {4, 6, 5, 7, 8},
                                        {6, 6, 7, 6, 4} };
int rows = mas2.GetUpperBound(0) + 1;
int columns = mas2.Length / rows;

int result = ds.Calculate(mas2);

Console.WriteLine("Дан массив: ");

for (int i = 0; i < rows; i++) 
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write($"{mas2[i,j]} \t");
    }
    Console.WriteLine();
}

Console.WriteLine();
Console.WriteLine();

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine($"Количество нечетных элементов в массиве: {result}");
