using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<int> numbers = new List<int>();

        bool keepRunning = true;

        while (keepRunning)
        {
            Console.WriteLine("P - Print numbers");
            Console.WriteLine("A - Add a number");
            Console.WriteLine("M - Display mean");
            Console.WriteLine("S - Display smallest number");
            Console.WriteLine("L - Display largest number");
            Console.WriteLine("F - Find a number (Bonus)");
            Console.WriteLine("C - Clear the list (Bonus)");
            Console.WriteLine("Q - Quit");
            Console.WriteLine("==============================");

            Console.Write("Enter your choice: ");

            string choice = Console.ReadLine();

            if (choice == null)
                continue;

            choice = choice.ToUpper();

            switch (choice)
            {
                // ================= PRINT =================
                case "P":

                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("[] - the list is empty");
                    }
                    else
                    {
                        Console.Write("[ ");

                        for (int i = 0; i < numbers.Count; i++)
                        {
                            Console.Write(numbers[i] + " ");
                        }

                        Console.WriteLine("]");
                    }

                    break;

                // ================= ADD =================
                case "A":

                    Console.Write("Enter an integer to add: ");

                    int num = Convert.ToInt32(Console.ReadLine());

                    // BONUS: منع التكرار
                    if (numbers.Contains(num))
                    {
                        Console.WriteLine(num + " already exists in the list");
                    }
                    else
                    {
                        numbers.Add(num);

                        Console.WriteLine(num + " added");
                    }

                    break;

                // ================= MEAN =================
                case "M":

                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to calculate the mean - no data");
                    }
                    else
                    {
                        int sum = 0;

                        for (int i = 0; i < numbers.Count; i++)
                        {
                            sum += numbers[i];
                        }

                        double mean = (double)sum / numbers.Count;

                        Console.WriteLine("The mean is " + mean);
                    }

                    break;

                // ================= SMALLEST =================
                case "S":

                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the smallest number - list is empty");
                    }
                    else
                    {
                        int smallest = numbers[0];

                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] < smallest)
                            {
                                smallest = numbers[i];
                            }
                        }

                        Console.WriteLine("The smallest number is " + smallest);
                    }

                    break;

                // ================= LARGEST =================
                case "L":

                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("Unable to determine the largest number - list is empty");
                    }
                    else
                    {
                        int largest = numbers[0];

                        for (int i = 1; i < numbers.Count; i++)
                        {
                            if (numbers[i] > largest)
                            {
                                largest = numbers[i];
                            }
                        }

                        Console.WriteLine("The largest number is " + largest);
                    }

                    break;

                // ================= FIND NUMBER (BONUS) =================
                case "F":

                    if (numbers.Count == 0)
                    {
                        Console.WriteLine("The list is empty");
                    }
                    else
                    {
                        Console.Write("Enter a number to search for: ");

                        int searchNumber = Convert.ToInt32(Console.ReadLine());

                        int index = numbers.IndexOf(searchNumber);

                        if (index != -1)
                        {
                            Console.WriteLine(searchNumber + " found at index " + index);
                        }
                        else
                        {
                            Console.WriteLine(searchNumber + " was not found");
                        }
                    }

                    break;

                // ================= CLEAR LIST (BONUS) =================
                case "C":

                    numbers.Clear();

                    Console.WriteLine("List cleared");

                    break;

                // ================= QUIT =================
                case "Q":

                    Console.WriteLine("Goodbye");

                    keepRunning = false;

                    break;

                // ================= INVALID INPUT =================
                default:

                    Console.WriteLine("Unknown selection, please try again");

                    break;
            }
        }
    }
}
