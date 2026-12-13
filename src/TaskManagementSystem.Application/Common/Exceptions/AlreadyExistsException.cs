namespace TaskManagementSystem.Application.Common.Exceptions;

public class AlreadyExistsException : Exception
{
    public string ResourceName {get; set;}
    public string PropertyName {get; set;}
    public object PropertyValue {get; set;}
    public AlreadyExistsException(
        string resourceName,
        string propertyName,
        object propertyValue) 
        : base(
            $"'{propertyValue}' {propertyName.ToLower()} değerine sahip {resourceName.ToLower()} zaten mevcut.")
    {
        ResourceName = resourceName;
        PropertyName = propertyName;
        PropertyValue = propertyValue;
    }
}