namespace _02_oop_exceptions;

internal class Developer : Employee
{
    public DeveloperType Level
    {
        get;
        set;
    }


    public Developer(string fullName, int baseSalary, DeveloperType level) : base(fullName, baseSalary)
    {
        Level = level;
    }

    public override int CalculateSalary()
    {
        return BaseSalary + (int)Level;
    }
}

