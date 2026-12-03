using Tyuiu.TaranIV.Sprint4.Task6.V10.Lib;

Console.Title = "Спринт #4 | Выполнил: Таран И. В. | ПКТб-26-1";
Console.WriteLine("***************************************************************************");
Console.WriteLine("* Спринт #4                                                               *");
Console.WriteLine("* Тема: Класс Array                                                       *");
Console.WriteLine("* Задание #4.6                                                            *");
Console.WriteLine("* Вариант #10                                                             *");
Console.WriteLine("* Выполнил: Таран Иван Владимирович | ПКТб-26-1                           *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* УСЛОВИЕ:                                                                *");
Console.WriteLine("* Вывести элементы массива, длина которых меньше 7 символов.              *");
Console.WriteLine("***************************************************************************");
Console.WriteLine("* ИСХОДНЫЕ ДАННЫЕ:                                                        *");
Console.WriteLine("***************************************************************************");

DataService ds = new DataService();

string[] arr = new string[] { "Театр", "Кино", "Музей", "Парк", "Зоопарк", "Концерт", "Выставка" };

string[] res = ds.Calculate(arr);

Console.Write("Исходный массив: ");

for (int i = 0; i < arr.Length; i++) 
{
    Console.Write($"{arr[i]} \t");
}

Console.WriteLine();
Console.WriteLine();


Console.WriteLine("***************************************************************************");
Console.WriteLine("* РЕЗУЛЬТАТ:                                                              *");
Console.WriteLine("***************************************************************************");

Console.WriteLine("Элементы, которые имеют меньше 7 символов: ");
Console.WriteLine();


for (int i = 0; i < res.Length; i++)
{
    Console.Write($"{res[i]} \t");
}

Console.ReadKey();

