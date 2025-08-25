using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Hahn.CleanArch.Domain.Common;

namespace Hahn.CleanArch.Domain.Tasks;
public sealed class TaskCompletedEvent(Guid taskId) : DomainEventBase { public Guid TaskId { get; } = taskId; }

