using System;
using System.Collections.Generic;

namespace ConsoleApp2;

internal class Program
{
    static List<int> list = new List<int>();

    static Random random = new Random();    
    static void Main(string[] args)
    {
        InitializeList(10, 1, 10);
        while (true)
        {
            asciititle();

            int cNum = 0;
            try
            {
                cNum = writeMenu();
            }
            catch (Exception e)
            {
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(e.Message);
                Console.ForegroundColor = ConsoleColor.White;
            }


            Console.WriteLine($"Chosen number: {cNum}");

            menuswitch(cNum);
            Console.ReadKey();
        }


    }

    static void InitializeList(int num, int min, int max)
    {
        for (int i = 0; i < num; i++)
        {
            list.Add(random.Next(min, max));
        }
    }

    static void menuswitch(int cNum)
    {
        switch (cNum)
        {
            case 1:
                Console.WriteLine(String.Join(';', list));
                break;
            case 2:
                Console.WriteLine("Specify the number that you would like to add to the list!");
                Console.Write(" Number: ");
                int valueToAdd = CheckNum();
                list.Add(valueToAdd);
                break;
            case 3:
                Console.WriteLine($"The largest number: {list.Max()}");
                break;
            case 4:
                Console.WriteLine($"The smallest number: {list.Min()}");
                break;
            case 5:
                Console.WriteLine("Please specify which number you would like to remove");
                Console.Write($" Number: ");
                int num2del = CheckNum();
                list.Remove(num2del);
                break;
            case 6:
                Environment.Exit(0);
                break;
            default:
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine("Number has to be between 1-6");
                Console.ForegroundColor = ConsoleColor.White;
                break;
        }
    }
    static int CheckNum()
    {
        int chosenNum = 0;
        if (int.TryParse(Console.ReadLine(), out chosenNum))
        {
            return chosenNum;
        }
        else
        {
            Console.WriteLine("Invalid number");
            return default;
        }
    }
    static int writeMenu()
    {

        Console.ForegroundColor = ConsoleColor.Cyan;

        Console.WriteLine("     [1] List data        [4] Smallest data"); Console.WriteLine(" ");

        Console.WriteLine("     [2] Create data      [5] Delete data"); Console.WriteLine(" ");

        Console.WriteLine("     [3] Largest data     [6] Exit"); Console.WriteLine(" ");

        int chosenNum = CheckNum();
        if ( chosenNum < 1 || chosenNum > 6)
        {
            throw new Exception("Not a valid option");
        }
        return chosenNum;
    }
    static void asciititle()
    {
        Console.Clear();

        Console.ForegroundColor = ConsoleColor.Blue;
        Console.WriteLine("  /$$$$$$  /$$                                              ");
        Console.WriteLine(" /$$__  $$| $$                                              ");
        Console.WriteLine("| $$  \\__/| $$$$$$$   /$$$$$$   /$$$$$$   /$$$$$$$  /$$$$$$ ");
        Console.WriteLine("| $$      | $$__  $$ /$$__  $$ /$$__  $$ /$$_____/ /$$__  $$");
        Console.WriteLine("| $$      | $$  \\ $$| $$  \\ $$| $$  \\ $$|  $$$$$$ | $$$$$$$$");
        Console.WriteLine("| $$    $$| $$  | $$| $$  | $$| $$  | $$ \\____  $$| $$_____/");
        Console.WriteLine("|  $$$$$$/| $$  | $$|  $$$$$$/|  $$$$$$/ /$$$$$$$/|  $$$$$$$");
        Console.WriteLine(" \\______/ |__/  |__/ \\______/  \\______/ |_______/  \\_______/");
        Console.WriteLine("                                                             ");
        Console.WriteLine("                                                             ");
        Console.WriteLine("                                                             ");

    }
}
