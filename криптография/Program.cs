using System;

class Program
{
    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n1 - Проверка числа на простоту");
            Console.WriteLine("2 - Поиск максимума, минимума и среднего");
            Console.WriteLine("3 - Найти все делители числа");
            Console.WriteLine("4 - Выход");
            Console.Write("Выберите действие: ");

            try
            {
                int action = Convert.ToInt32(Console.ReadLine());

                if (action == 1)
                {
                    Console.Write("\nВведите целое число больше 1: ");
                    int number = Convert.ToInt32(Console.ReadLine());

                    if (number <= 1)
                    {
                        Console.WriteLine("Число должно быть больше 1.");
                    }
                    else
                    {
                        bool isPrime = true;
                        for (int i = 2; i < number; i++)
                        {
                            if (number % i == 0)
                            {
                                isPrime = false;
                                break;
                            }
                        }

                        if (isPrime)
                        {
                            Console.WriteLine($"Число {number} - простое.");
                        }
                        else
                        {
                            Console.WriteLine($"Число {number} - составное.");
                        }
                    }
                }
                else if (action == 2)
                {
                    Console.WriteLine("\nВводите числа (0 - закончить ввод):");
                    int count = 0;
                    int sum = 0;
                    int max = 0;
                    int min = 0;

                    while (true)
                    {
                        Console.Write("Число: ");
                        int x = Convert.ToInt32(Console.ReadLine());

                        if (x == 0)
                        {
                            break;
                        }

                        if (count == 0)
                        {
                            max = x;
                            min = x;
                        }
                        else
                        {
                            if (x > max) max = x;
                            if (x < min) min = x;
                        }

                        sum += x;
                        count++;
                    }

                    if (count == 0)
                    {
                        Console.WriteLine("Ни одного числа не введено.");
                    }
                    else
                    {
                        double avg = (double)sum / count;
                        Console.WriteLine($"Максимум: {max}");
                        Console.WriteLine($"Минимум: {min}");
                        Console.WriteLine($"Среднее: {Math.Round(avg, 2)}");
                    }
                }
                else if (action == 3)
                {
                    Console.Write("\nВведите положительное число: ");
                    int numToFactor = Convert.ToInt32(Console.ReadLine());

                    if (numToFactor <= 0)
                    {
                        Console.WriteLine("Число должно быть больше 0.");
                    }
                    else
                    {
                        Console.Write($"Делители числа {numToFactor}: ");
                        for (int i = 1; i <= numToFactor; i++)
                        {
                            if (numToFactor % i == 0)
                            {
                                Console.Write(i + " ");
                            }
                        }
                        Console.WriteLine();
                    }
                }
                else if (action == 4)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Нет такого пункта.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка! Вводите только целые числа.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Ошибка! Слишком большое число.");
            }
        }
    }
}

