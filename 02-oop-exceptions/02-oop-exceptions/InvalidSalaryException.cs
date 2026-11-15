namespace _02_oop_exceptions;
internal class InvalidSalaryException : Exception
{
    public int AttemptedValue { get; }
    public InvalidSalaryException() { }

    public InvalidSalaryException(string message) : base(message) { }

    public InvalidSalaryException(string message, Exception inner) : base(message, inner) { }

    public InvalidSalaryException(string message, int value) : base(message) 
    { 
        AttemptedValue = value;
    }

}

