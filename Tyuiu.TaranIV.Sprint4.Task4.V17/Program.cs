using Tyuiu.TaranIV.Sprint4.Task4.V17.Lib;

Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Двумерные массивы. (ввод с клавиатуры)                            *");
Console.WriteLine("* Задание #4.4                                                            *");
Console.WriteLine("* Вариант #17                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Найти сумму четных элементов массива.                                   *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");


DataService ds = new DataService();

Console.Write("Введите количество строк в массиве: ");
int rows = Convert.ToInt32(Console.ReadLine());

Console.Write("Введите количество столбцов в массиве: ");
int columns = Convert.ToInt32(Console.ReadLine());

int[,] matrix = new int[rows, columns];


for (int i = 0; i < rows; i++)
{
	for (int j = 0; j < columns; j++)
	{
		Console.Write($"Введите значение {i},{j} элемента массива: ");
		matrix[i,j] = Convert.ToInt32(Console.ReadLine());
	}
}

Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("\nМассив: ");

for (int i = 0; i < rows; i++)
{
    for (int j = 0; j < columns; j++)
    {
        Console.Write($"{matrix[i, j]} \t");
    }
    
    Console.WriteLine();
}

Console.WriteLine();

int res = ds.Calculate(matrix);

Console.WriteLine($"Сумма четных элементов массива: {res}");

Console.ReadKey();