namespace ClinicFlow.Domain.Common.Primitives;

public abstract class AuditableEntity : Entity
{
    public DateTimeOffset CreatedAtUtc { get; set; }
    public string? CreatedBy { get; set; }
    public DateTimeOffset? LastModifiedAtUtc { get; set; }
    public string? LastModifiedBy { get; set; }

   
    protected AuditableEntity() { }

    protected AuditableEntity(Guid id) : base(id) { }

   
}