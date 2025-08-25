using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hahn.CleanArch.Domain.Common;
public abstract class DomainEventBase { public DateTime OccurredOn { get; } = DateTime.UtcNow; }

