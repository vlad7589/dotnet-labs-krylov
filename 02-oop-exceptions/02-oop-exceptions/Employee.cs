namespace _02_oop_exceptions;
internal abstract class Employee : IComparable<Employee>
{
    public string FullName
    {
        get;
        set => field = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Name cant be empty.") : value;
    }

    public int BaseSalary
    {
        get;
        set => field = value <= 0 ? throw new InvalidSalaryException("Base Salary could not be negative or null.", value) : value;
    }

    public Employee(string fullName, int baseSalary)
    {
        FullName = fullName;
        BaseSalary = baseSalary;
    }

    public virtual int CalculateSalary() => BaseSalary;

    public int CompareTo(Employee? other) => CalculateSalary().CompareTo(other?.CalculateSalary() ?? 0);

    public override string ToString() => $"{FullName,-20} {GetType().Name,-10} {CalculateSalary()}";
}

