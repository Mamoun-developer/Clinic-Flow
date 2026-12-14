namespace ClinicFlow.Domain.Common.Primitives;

public abstract class Entity : IEquatable<Entity>
{
    public Guid Id {get; protected set;}

     private readonly List<IDomainEvent> _domainEvents = [];

    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();


    protected Entity() {}

    protected Entity(Guid id) => Id = id;

    public bool Equals(Entity? other)
    {
        if (other is null || other.GetType() != GetType())
            return false;
        
        return other.Id == Id;
    }
 
    public override bool Equals(object? obj) => obj is Entity entity && Equals(entity);

    public override int GetHashCode() => Id.GetHashCode() * 41;


    public static bool operator ==(Entity? first, Entity? second) => 
        first is not null && second is not null && first.Equals(second);

    public static bool operator !=(Entity? first, Entity? second) => !(first == second);

     protected void RaiseDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Add(domainEvent);
    }

    protected void DeleteDomainEvent(IDomainEvent domainEvent)
    {
        _domainEvents.Remove(domainEvent);
    }

    public void ClearDomainEvents()
    {
        _domainEvents.Clear();
    }
    
}