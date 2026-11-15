namespace _02_oop_exceptions;

internal class Manager : Employee
{
    public int SubordinatesCount 
    {
        get;
        set => field = value <= 0 ? throw new InvalidSalaryException("Subordinates Count could not be negative or null.") : value;
    }

    public int BonusPerSubordinate
    {
        get;
        set => field = value <= 0 ? throw new InvalidSalaryException("Bonus per Subordinate could not be negative or null.") : value;
    }

    public Manager(string fullName, int baseSalary, int subordinatesCount, int bonusPerSubordinate)
    : base(fullName, baseSalary)
    {
        SubordinatesCount = subordinatesCount;
        BonusPerSubordinate = bonusPerSubordinate;
    }

    public override int CalculateSalary()
    {
        return BaseSalary + SubordinatesCount * BonusPerSubordinate;
    }

}
