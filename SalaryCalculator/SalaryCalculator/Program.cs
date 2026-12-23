internal class Program 
{

    static void Main(string[] args) 
    {
        Console.WriteLine("Enter your full name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Enter your monthly gross salary in $: ");
        decimal salary = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter your extra hours: ");
        decimal hours = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter your hourly rate in $: ");
        decimal hourlyRate = decimal.Parse(Console.ReadLine());

        salary += hours * hourlyRate;

        Console.WriteLine("Enter your tax rate as a percentage: ");
        decimal tax = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter your monthly expenses: ");
        decimal expenses = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Enter price of a dream item you want to buy: ");
        decimal price = decimal.Parse(Console.ReadLine());

        decimal savings = salary - salary * tax / 100 - expenses;

        Console.WriteLine("═══════════════════════════════");
        Console.WriteLine($"SALARY SUMMARY: {name}");
        Console.WriteLine("═══════════════════════════════");
        Console.WriteLine($"Gross Monthly: ${salary:N2}");
        Console.WriteLine($"Taxes per month: ${salary * tax/100:N2}");
        Console.WriteLine($"Net salary: ${salary - salary * tax / 100:N2}");
        Console.WriteLine($"Expenses: ${expenses:N2}");
        Console.WriteLine($"Monthly savings: ${savings:N2}");
        Console.WriteLine($"Annual gross salary: ${salary * 12:N2}");
        Console.WriteLine("───────────────────────────────");
        Console.WriteLine($"Dream: ${price:N2}");
        if (savings <= 0)
        {
            Console.WriteLine("Not enough funds");
        }
        else
        {
            int totalMonths = (int)Math.Ceiling(price / savings);
            int years = totalMonths / 12;
            int months = totalMonths % 12;

            Console.WriteLine($"Save for {years} years and {months} months");
        }
    }

}