namespace RestoranApp.BLL.Exceptions;

public class ValidationException : Exception
{
    public  ValidationException(string message)
        : base(message)
    {
    }
    
    public ValidationException(string name, string message) 
        : base($"Validation failed for \"{name}\": {message}")
    {
    }
}