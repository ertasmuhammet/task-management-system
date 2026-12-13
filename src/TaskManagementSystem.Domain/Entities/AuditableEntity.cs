namespace TaskManagementSystem.Domain.Entities;

public abstract class AuditableEntity : BaseEntity
{
    public Guid? CreatedBy { get; set; }

    public DateTime CreatedAt { get; set; }

     public Guid? UpdatedBy { get; set; }

      public DateTime? UpdatedAt { get; set; }

      public bool IsDeleted { get; set; }

      public Guid? DeletedBy { get; set; }

      public DateTime? DeletedAt { get; set; }
}