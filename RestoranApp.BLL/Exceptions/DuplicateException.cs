namespace RestoranApp.BLL.Exceptions;

public class DuplicateException : Exception
{
    public DuplicateException(string message) : base(message)
    {
    }
    
    public DuplicateException(string entityName, string fieldName, object value)
        : base($"Entity \"{entityName}\" with \"{fieldName}\" \"{value}\" already exists.")
    {
    }
}