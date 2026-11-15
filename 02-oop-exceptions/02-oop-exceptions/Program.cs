namespace _02_oop_exceptions;

public class Program
{
    private static readonly List<Employee> _employees = new()
    {
        new Manager("Mr. Garrison", 3000, 10, 50),
        new Developer("John Doe", 500, DeveloperType.Junior),
        new Developer("Stan Marsh", 6000, DeveloperType.Senior)
    };
    static void Main(string[] args)
    {
        bool isRunning = true;

        while (isRunning)
        {
            int choice = processMenu();

            switch (choice)
            {
                case 0: isRunning = false; break;
                case 1: AddEmployee(); break;
                case 2: ShowListOfEmployees(); break;
                case 3: ShowTotalPayroll(); break;
                case 4: ShowSortedBySalary(); break;
                default: break;
            }
        }
    }

    private static void ShowSortedBySalary()
    {
        _employees.Sort((a, b) => b.CompareTo(a));
        ShowListOfEmployees();
    }

    private static void ShowTotalPayroll()
    {
        int totalPayroll = 0;

        _employees.ForEach(emp => totalPayroll += emp.CalculateSalary());

        Console.WriteLine($"Total payroll: {totalPayroll}");
    }

    private static void ShowListOfEmployees()
    {
        Console.WriteLine(string.Join("\n", _employees));
    }

    private static void AddEmployee()
    {
        Console.WriteLine("Chose type of Employee\n1. Manager\n2. Developer");
        int choice = ReadInt("Your choice: ", 1, 2);
        
        Console.Write("Full Name: ");
        string? fullName = Console.ReadLine();
        
        // Checking of negative salary is omitted due to lab requirements (Code shoud show processing custom exception, like InvalidSalaryException)
        int baseSalary = ReadInt("Base salary: ");

        Employee newEmployee;
        try
        {
            switch (choice)
            {
                case 1:
                    int subordinatesCount = ReadInt("Subordinates Count: ", 0);
                    int bonusPerSubordinate = ReadInt("Bonus Per Subordinate: ", 0);
                    newEmployee = new Manager(fullName, baseSalary, subordinatesCount, bonusPerSubordinate);
                    break;
                case 2:
                    Console.WriteLine("Chose developer lvl\n1. Junior\n2. Middle\n3. Senior");
                    DeveloperType level = ReadInt("Your choice: ", 1, 3) switch
                    {
                        1 => DeveloperType.Junior,
                        2 => DeveloperType.Middle,
                        3 => DeveloperType.Senior,
                        _ => throw new ArgumentOutOfRangeException()
                    };
                    newEmployee = new Developer(fullName, baseSalary, level);
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }

            _employees.Add(newEmployee);
        }
        catch (InvalidSalaryException ex)
        {
            Console.WriteLine($"[Custom] Salary error: {ex.Message} (attempted: {ex.AttemptedValue})");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"[Built-in] Invalid data: {ex.Message}");
        }
    }

    private static int processMenu()
    {
        Console.WriteLine("\n=== Menu ===");
        Console.WriteLine("0. Exit");
        Console.WriteLine("1. Add Employee");
        Console.WriteLine("2. Show list of Empoyees");
        Console.WriteLine("3. Show total payroll");
        Console.WriteLine("4. Show Employees sorted by salary");

        return ReadInt("Your choice: ", 0, 4);
    }

    private static int ReadInt(string message, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(message);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Incorect value. Write whole number in range [{min}, {max}].");
        }
    }
}