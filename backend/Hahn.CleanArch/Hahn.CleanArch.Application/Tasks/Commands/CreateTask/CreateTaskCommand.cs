using System;
using MediatR;

namespace Hahn.CleanArch.Application.Tasks.Commands.CreateTask
{
    public sealed record CreateTaskCommand(string Title, string? Description) : IRequest<Guid>;
}
