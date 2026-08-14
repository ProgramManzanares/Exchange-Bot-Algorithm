namespace Exchanges.Domain.Common;

public abstract class BaseEntity
{
    public Guid Id { get; protected init; } = Guid.NewGuid();

    public override bool Equals(object? obj)
    {
        return obj is BaseEntity other && other.GetType() == GetType() && other.Id == Id;
    }

    public override int GetHashCode() => HashCode.Combine(GetType(), Id);
}
