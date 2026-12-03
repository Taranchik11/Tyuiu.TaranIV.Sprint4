using Tyuiu.TaranIV.Sprint4.Task7.V27.Lib;

Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Добавление к решению итоговых проектов по спринту                 *");
Console.WriteLine("* Задание #4.7                                                            *");
Console.WriteLine("* Вариант #27                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Преобразовать строку в матрицу и подсчитать количество четных чисел.    *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();

int n = 4;
int m = 3;

string str = "583197256891";
int[,] mtrx = new int[n, m];
int res = ds.Calculate(n, m, str);

Console.WriteLine($"Дана исходная строка: {str}");

Console.WriteLine();

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Преобразование строки в матрицу 4x3: ");

int index = 0;

for (int i = 0; i < n; i++) 
{
    for (int j = 0; j < m; j++) 
    {
        Console.Write($"{str[index]} \t");
        index++;
    }
    Console.WriteLine();
}

Console.WriteLine($"Количество четных чисел в матрице: {res}");

Console.ReadKey();