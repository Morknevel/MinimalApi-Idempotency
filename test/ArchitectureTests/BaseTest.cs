using System.Reflection;
using ProjectName.Application.Messaging;
using ProjectName.Domain.Models;
using ProjectName.Persistence.DomainEvents;
using Web.Api;

namespace ArchitectureTests;

public abstract class BaseTest
{
    protected static readonly Assembly DomainAssembly = typeof(Todo).Assembly;
    protected static readonly Assembly ApplicationAssembly = typeof(ICommand).Assembly;
    protected static readonly Assembly InfrastructureAssembly = typeof(IDomainEventsDispatcher).Assembly;
    protected static readonly Assembly PresentationAssembly = typeof(Program).Assembly;
}
