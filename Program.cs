using static System.Console;
using static System.Convert;

class Program
{
    static void Main()
    {
        WriteLine("Welcome to the simple stats calculator:");

        int count = 0;
        double total = 0.0;
        double min = 0.0, max = 0.0;

        bool keepGoing = true;

        while (keepGoing)
        {
            Write("Enter value: ");
            string line = ReadLine();
            if (string.IsNullOrWhiteSpace(line))
            {
                WriteLine("You must enter a value.");
                continue;
            }
            double value;
            try
            {
            value = ToDouble(line);
                }
            catch (FormatException)
            {
                WriteLine("The input format is incorrect. Please enter valid number");
                continue;
            }   

            count++;
            total += value;

            if (count == 1)
            {
                min = value;
                max = value;
            }
            else
            {
                if (value < min) min = value;
                if (value > max) max = value;
            }

            double average = total / count;

            WriteLine($"Count: {count}");
            WriteLine($"Total: {total}");
            WriteLine($"Min: {min}");
            WriteLine($"Max: {max}");
            WriteLine($"Average: {average}");

            Write("\nAdd another value: [y/n] ");
            string response = ReadLine();
            keepGoing = (response.Trim().ToLower() == "y");
        }

        WriteLine("I hope you got the information you are after!");
    }
}