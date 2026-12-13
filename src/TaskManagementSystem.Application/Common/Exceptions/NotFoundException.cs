using System.Reflection.Metadata;

namespace TaskManagementSystem.Application.Common.Exceptions;

public class NotFoundException : Exception
{
    public string EntityName {get; set;}
    public object Key {get; set;}
    public NotFoundException(string entityName, object key) 
        : base($"{entityName} '{key}' bulunamadı.")
    {
        EntityName = entityName;
        Key = key;
    }
}