namespace SMS.App.Exceptions;

public class BelowMinimumGPAException : Exception
{
    public double CurrentCGPA { get; }
    public const double MinimumRequired = 2.0;

    public BelowMinimumGPAException(string studentName, double cgpa)
        : base($"Student '{studentName}' CGPA {cgpa:F2} is below Preston's minimum requirement of {MinimumRequired}.")
    {
        CurrentCGPA = cgpa;
    }
}