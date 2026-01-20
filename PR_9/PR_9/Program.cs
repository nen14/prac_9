//**************************************
//* Практическая работа №9             *
//* Выполнил: Щур А.В.,группа 2-ИСПД   *
//* Задание:Практическая работа 9      *
//**************************************

using System;
using System.Linq.Expressions;

class Program
{
    static void Main()
    {
        try
        {
            int[] array1 = new int[8];
            int[] array2 = new int[8];
            int[] array3 = new int[8];
            
            Console.WriteLine("Введите 8 чисел от 10 до 30 для первого массива:");
            for (int i = 0; i < 8; i++)
            {
                do
                {
                    Console.Write($"Элемент {i + 1}: ");
                    array1[i] = int.Parse(Console.ReadLine());
                } while (array1[i] < 10 || array1[i] > 30);
            }

            Console.WriteLine("\nВведите 8 чисел от 10 до 30 для второго массива:");
            for (int i = 0; i < 8; i++)
            {
                do
                {
                    Console.Write($"Элемент {i + 1}: ");
                    array2[i] = int.Parse(Console.ReadLine());
                } while (array2[i] < 10 || array2[i] > 30);
            }

            for (int i = 0; i < 8; i++)
            {
                array3[i] = array1[i] + array2[i];
            }

            Console.WriteLine("\nТретий массив (сумма элементов):");
            for (int i = 0; i < 8; i++)
            {
                Console.Write($"{array3[i]} ");
            }
            Console.WriteLine();

            double sum = 0;
            for (int i = 0; i < 8; i++)
            {
                sum += array3[i];
            }
            double average = sum / 8;

            Console.WriteLine($"Среднее арифметическое элементов третьего массива: {average}");

            Console.ReadKey();
        }
        catch (FormatException fEx)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {fEx.Message}");
            Console.ResetColor();
        }
        catch (OverflowException oEx)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"Ошибка: {oEx.Message}");
            Console.ResetColor();
        }
        catch (Exception ex)
        {
            Console.BackgroundColor = ConsoleColor.Red;
            Console.WriteLine($"Произошла ошибка: {ex.Message}");
            Console.ResetColor();
    }
    }
}
