using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;

namespace KariyerAI.Domain.Common;

public enum EntityAction
{
    Created,
    Modified,
    Deleted
}

public class DomainEventRegistry
{
    private static readonly Lazy<DomainEventRegistry> _instance = new(() => new DomainEventRegistry());
    public static DomainEventRegistry Instance => _instance.Value;

    private readonly ConcurrentDictionary<(Type EntityType, EntityAction Action), List<Func<object, IDomainEvent>>> _registry = new();

    public void Register<TEntity>(EntityAction action, Func<TEntity, IDomainEvent> eventFactory)
        where TEntity : class
    {
        var key = (typeof(TEntity), action);
        var factories = _registry.GetOrAdd(key, _ => new List<Func<object, IDomainEvent>>());
        lock (factories)
        {
            factories.Add(entity => eventFactory((TEntity)entity));
        }
    }

    public List<IDomainEvent> Resolve(object entity, EntityState state)
    {
        var action = state switch
        {
            EntityState.Added => EntityAction.Created,
            EntityState.Modified => EntityAction.Modified,
            EntityState.Deleted => EntityAction.Deleted,
            _ => (EntityAction?)null
        };

        if (action is null) return [];

        var key = (entity.GetType(), action.Value);
        if (!_registry.TryGetValue(key, out var factories)) return [];

        lock (factories)
        {
            return factories.Select(f => f(entity)).ToList();
        }
    }
}
