using System;
using System.Diagnostics;

namespace Lab3.Var10.Krivov
{
    class Program
    {
        static Random rnd = new Random();

        static void Main(string[] args)
        {
            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.WriteLine("=== Главное меню ===");
                Console.WriteLine("1. Отгадай ответ");
                Console.WriteLine("2. Об авторе");
                Console.WriteLine("3. Сортировка массива");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите пункт меню: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        PlayGame();
                        break;
                    case "2":
                        ShowAbout();
                        break;
                    case "3":
                        SortArrays();
                        break;
                    case "4":
                        exit = ExitProgram();
                        break;
                    default:
                        Console.WriteLine("Неверный пункт меню. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        static void PlayGame()
        {
            Console.Clear();
            Console.WriteLine("=== Отгадай ответ ===");
            Console.WriteLine("f = log_b(sqrt(b) + sin(a)) * cos^3(a)");
            Console.WriteLine("a в радианах. ОДЗ: b > 0, b != 1, sqrt(b) + sin(a) > 0\n");

            double a = GetDoubleInput("Введите a: ", null);
            double b = GetDoubleInput("Введите b: ", val =>
            {
                if (val <= 0) return "b должно быть > 0";
                if (Math.Abs(val - 1) < 1e-9) return "b не должно быть равно 1";
                if (Math.Sqrt(val) + Math.Sin(a) <= 0) return "sqrt(b) + sin(a) должно быть > 0";
                return null;
            });

            double correctAnswer = Math.Round(Compute(a, b), 2);
            PlayGuessGame(correctAnswer);

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static double Compute(double a, double b)
        {
            return Math.Log(Math.Sqrt(b) + Math.Sin(a), b) * Math.Pow(Math.Cos(a), 3);
        }

        static void PlayGuessGame(double correctAnswer)
        {
            Console.WriteLine("\nВведите ответ (округлите до 2 знаков):");
            int attempts = 3;
            bool guessed = false;

            while (attempts > 0 && !guessed)
            {
                Console.Write($"Осталось попыток: {attempts}. Ответ: ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out double userAnswer))
                {
                    if (Math.Abs(correctAnswer - Math.Round(userAnswer, 2)) < 0.001)
                    {
                        Console.WriteLine("Верно! Вы отгадали.");
                        guessed = true;
                    }
                    else
                    {
                        attempts--;
                        if (attempts > 0)
                            Console.WriteLine($"Неверно. Осталось {attempts} попыток.");
                        else
                            Console.WriteLine($"Неверно. Правильный ответ: {correctAnswer:F2}");
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введено не число.");
                }
            }
        }

        static void ShowAbout()
        {
            Console.Clear();
            Console.WriteLine("=== Об авторе ===");
            Console.WriteLine("ФИО: Кривов Илья Дмитриевич");
            Console.WriteLine("Группа: 6102-090301D");
            Console.WriteLine("Вариант: 10");
            Console.WriteLine("\nНажмите любую клавишу для возврата...");
            Console.ReadKey();
        }

        static void SortArrays()
        {
            Console.Clear();
            Console.WriteLine("=== Сортировка массива ===");
            Console.WriteLine("Вариант 10: Сортировка Шелла и Сортировка выбором\n");

            int n = GetIntInput("Введите размер массива n: ", val => val > 0 ? null : "Размер должен быть больше 0");

            int[] original = CreateArray(n);
            Console.WriteLine("\nИсходный массив:");
            PrintArray(original);

            int[] arr1 = CopyArray(original);
            int[] arr2 = CopyArray(original);

            Stopwatch sw1 = new Stopwatch();
            sw1.Start();
            int[] sorted1 = ShellSort(arr1);
            sw1.Stop();

            Stopwatch sw2 = new Stopwatch();
            sw2.Start();
            int[] sorted2 = SelectionSort(arr2);
            sw2.Stop();

            Console.WriteLine("\nОтсортированный массив (Сортировка Шелла):");
            PrintArray(sorted1);

            Console.WriteLine("\nОтсортированный массив (Сортировка выбором):");
            PrintArray(sorted2);

            Console.WriteLine($"\nВремя сортировки Шелла: {sw1.Elapsed.TotalMilliseconds:F4} мс");
            Console.WriteLine($"Время сортировки выбором: {sw2.Elapsed.TotalMilliseconds:F4} мс");

            Console.WriteLine("\nНажмите любую клавишу для возврата в меню...");
            Console.ReadKey();
        }

        static bool ExitProgram()
        {
            bool result = false;
            bool confirm = false;

            while (!confirm)
            {
                Console.Write("Вы действительно хотите выйти? (д/н): ");
                string answer = Console.ReadLine().ToLower();

                if (answer == "д")
                {
                    result = true;
                    confirm = true;
                }
                else if (answer == "н")
                {
                    result = false;
                    confirm = true;
                }
                else
                {
                    Console.WriteLine("Ошибка: введите 'д' или 'н'.");
                }
            }

            return result;
        }

        static double GetDoubleInput(string prompt, Func<double, string> validator)
        {
            double result = 0;
            bool valid = false;

            while (!valid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (double.TryParse(input, out result))
                {
                    string error = validator?.Invoke(result);
                    if (string.IsNullOrEmpty(error))
                    {
                        valid = true;
                    }
                    else
                    {
                        Console.WriteLine(error);
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введено не число.");
                }
            }

            return result;
        }

        static int GetIntInput(string prompt, Func<int, string> validator)
        {
            int result = 0;
            bool valid = false;

            while (!valid)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();

                if (int.TryParse(input, out result))
                {
                    string error = validator?.Invoke(result);
                    if (string.IsNullOrEmpty(error))
                    {
                        valid = true;
                    }
                    else
                    {
                        Console.WriteLine(error);
                    }
                }
                else
                {
                    Console.WriteLine("Ошибка: введено не число.");
                }
            }

            return result;
        }

        static int[] CreateArray(int length)
        {
            int[] arr = new int[length];
            for (int i = 0; i < length; i++)
            {
                arr[i] = rnd.Next(1, 100);
            }
            return arr;
        }

        static int[] CopyArray(int[] original)
        {
            int[] copy = new int[original.Length];
            Array.Copy(original, copy, original.Length);
            return copy;
        }

        static void PrintArray(int[] arr)
        {
            if (arr.Length > 10)
            {
                Console.WriteLine("Массивы не могут быть выведены на экран, так как длина массива больше 10");
            }
            else
            {
                Console.WriteLine(string.Join(" ", arr));
            }
        }

        static int[] ShellSort(int[] arr)
        {
            int n = arr.Length;

            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j;
                    for (j = i; j >= gap && arr[j - gap] > temp; j -= gap)
                    {
                        arr[j] = arr[j - gap];
                    }
                    arr[j] = temp;
                }
            }

            return arr;
        }

        static int[] SelectionSort(int[] arr)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;

                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }

                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }

            return arr;
        }
    }
}