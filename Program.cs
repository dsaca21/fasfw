using System;
using System.Data;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("Введите математическое выражение (или 'exit' для выхода):");

        while (true)
        {
            Console.Write("> ");
            string input = Console.ReadLine();

            if (string.Equals(input, "exit", StringComparison.OrdinalIgnoreCase))
                break;

            try
            {
                double result = EvaluateMathExpression(input);
                Console.WriteLine($"Результат: {result}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    static double EvaluateMathExpression(string expression)
    {
        expression = Regex.Replace(expression, @"\b([A-Za-z]+)\(", "Math.$1(", RegexOptions.IgnoreCase);

        var dataTable = new DataTable();

        var value = dataTable.Compute(expression, "");

        return Convert.ToDouble(value, CultureInfo.InvariantCulture);
    }
}
