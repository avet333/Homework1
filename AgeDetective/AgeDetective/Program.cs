internal class Program 
{
    static void Main(string[] Args) 
    {

        Console.WriteLine("Enter your full name: ");
        string name = Console.ReadLine();

        Console.WriteLine("Enter your birth year: ");
        int birthYear = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter your birth month(1-12): ");
        int birthMonth = int.Parse(Console.ReadLine());

        Console.WriteLine("Enter your birth day: ");
        int birthDay = int.Parse(Console.ReadLine());

        int age = DateTime.Now.Year - birthYear;
        long days = (DateTime.Now.Year - birthYear) * 365 ;
        int daysLeft = 365 - DateTime.Now.DayOfYear;

        DateTime date = new DateTime(birthYear, birthMonth, birthDay);
        

        Console.WriteLine("╔══════════════════════════════╗");
        Console.WriteLine($"AGE DETECTIVE - {name}");
        Console.WriteLine("╚══════════════════════════════╝");

        Console.WriteLine($"Born : {birthDay}/{birthMonth}/{birthYear}");
        Console.WriteLine($"Age : {DateTime.Now.Year-birthYear} years");
        Console.WriteLine($"In months : {age*12 + DateTime.Now.Month - birthMonth} months");
        Console.WriteLine($"In days : ~{days} days");
        Console.WriteLine($"In hours : ~{days*24} hours");

        Console.WriteLine("──────────────────────────────");
        Console.WriteLine($"Turns 100 : year {birthYear+100}");
        Console.WriteLine($"You were born on: {date.DayOfWeek}"); ;
        if (daysLeft == 0)
        {
            Console.WriteLine("Happy Birthday!");
        }
        else
        {
            Console.WriteLine($"Days until next birthday : ~{daysLeft}");
        }
    }
}