namespace Store.Domain;

public abstract class Entity
{
    // Sequential GUIDs index far better in PostgreSQL than random ones.
    public Guid Id { get; protected set; } = Guid.CreateVersion7();
}
