using System;

class Program
{
    /// <summary>
    /// Программа, которая запрашивает у пользователя число,
    /// пытается преобразовать его в целое число и обрабатывает возможные ошибки.
    /// </summary>
    static void Main()
    {
        Console.Write("Enter a number: ");
        string input = Console.ReadLine(); // считываем ввод пользователя

        try
        {
            int number = int.Parse(input); // стандартный способ преобразования строки в число (небезопасный)
            Console.WriteLine($"Parsed number: {number}");
        }
        catch (FormatException) // обработка ошибки формата (если ввод не является числом)
        {
            Console.WriteLine("Invalid input, not a number.");
        }

        Console.Write("Enter another number: ");
        input = Console.ReadLine(); // ввод пользователя снова

        if (int.TryParse(input, out int safeNumber)) // безопасный способ преобразования строки в число
        {
            Console.WriteLine($"Parsed number: {safeNumber}");
        }
        else // если преобразование не удалось
        {
            Console.WriteLine("Invalid input, not a number.");
        }
    }
}