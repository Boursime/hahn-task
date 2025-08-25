using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hahn.CleanArch.Domain.Common;
public abstract class Entity
{
    public Guid Id { get; protected set; } = Guid.NewGuid();
    private readonly List<DomainEventBase> _events = new();
    public IReadOnlyCollection<DomainEventBase> DomainEvents => _events;
    protected void AddDomainEvent(DomainEventBase e) => _events.Add(e);
    public void ClearDomainEvents() => _events.Clear();
}
