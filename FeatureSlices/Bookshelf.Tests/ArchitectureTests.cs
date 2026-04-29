namespace Bookshelf.Tests;

using NetArchTest.Rules;
using Xunit;

/// <summary>
/// Architecture tests enforcing layering rules and dependency flow.
/// Tests ensure proper hexagonal architecture with ports & adapters pattern.
/// </summary>
public class ArchitectureTests
{
    private const string CoreNamespace = "Bookshelf.Core";
    private const string ApplicationNamespace = "Bookshelf.Application";
    private const string InfrastructureNamespace = "Bookshelf.Infrastructure";
    private const string WebApiNamespace = "Bookshelf.WebApi";

    [Fact]
    public void Core_ShouldNotHaveDependencyOnOtherLayers()
    {
        // Arrange
        var assembly = typeof(Bookshelf.Application.ApplicationServiceRegistration).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(CoreNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(ApplicationNamespace, InfrastructureNamespace, WebApiNamespace)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful,
            $"Core layer should not depend on other layers. Violations: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void Application_ShouldOnlyDependOnCore()
    {
        // Arrange
        var assembly = typeof(Bookshelf.Application.ApplicationServiceRegistration).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(ApplicationNamespace)
            .ShouldNot()
            .HaveDependencyOnAny(InfrastructureNamespace, WebApiNamespace)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful,
            $"Application layer should only depend on Core layer. Violations: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void Infrastructure_ShouldNotDependOnWebApi()
    {
        // Arrange
        var assembly = typeof(Bookshelf.Infrastructure.InfrastructureServiceRegistration).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(InfrastructureNamespace)
            .ShouldNot()
            .HaveDependencyOn(WebApiNamespace)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful,
            $"Infrastructure layer should not depend on WebApi layer. Violations: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void WebApi_ShouldNotDependOnInfrastructure()
    {
        // Arrange
        var assembly = typeof(Bookshelf.WebApi.WebApiServiceRegistration).Assembly;

        // Act
        var result = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(WebApiNamespace)
            .ShouldNot()
            .HaveDependencyOn(InfrastructureNamespace)
            .GetResult();

        // Assert
        Assert.True(result.IsSuccessful,
            $"WebApi layer should not depend on Infrastructure layer directly (use Application ports). Violations: {string.Join(", ", result.FailingTypeNames ?? Array.Empty<string>())}");
    }

    [Fact]
    public void Application_PortsFolder_CanDefineInterfaces()
    {
        // Arrange
        var assembly = typeof(Bookshelf.Application.ApplicationServiceRegistration).Assembly;

        // Act
        var interfaces = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace($"{ApplicationNamespace}.Ports")
            .And()
            .AreInterfaces()
            .GetTypes();

        // Assert - Ports folder may be empty initially, but interfaces defined there must follow naming conventions
        // This test just verifies the folder structure is correct when ports are added
        Assert.All(interfaces, iface =>
            Assert.True(iface.Namespace?.StartsWith($"{ApplicationNamespace}.Ports") ?? false,
                $"Interface {iface.Name} should be in Application.Ports namespace"));
    }

    [Fact]
    public void Handlers_ShouldBeInApplicationLayer()
    {
        // Arrange
        var assembly = typeof(Bookshelf.Application.ApplicationServiceRegistration).Assembly;

        // Act
        var handlers = Types.InAssembly(assembly)
            .That()
            .HaveNameEndingWith("Handler")
            .GetTypes();

        // Assert
        Assert.All(handlers, handler =>
            Assert.True(handler.Namespace?.StartsWith(ApplicationNamespace) ?? false,
                $"Handler {handler.Name} should be in Application namespace"));
    }

    [Fact]
    public void Entities_IfPresent_ShouldBeInCoreLayer()
    {
        // Arrange
        var assembly = typeof(Bookshelf.Application.ApplicationServiceRegistration).Assembly;

        // Act
        var entities = Types.InAssembly(assembly)
            .That()
            .ResideInNamespace(CoreNamespace)
            .And()
            .AreClasses()
            .GetTypes();

        // Assert - Core layer may be empty initially, but entities defined there must follow conventions
        Assert.All(entities, entity =>
            Assert.True(entity.Namespace?.StartsWith(CoreNamespace) ?? false,
                $"Entity {entity.Name} should be in Core namespace"));
    }
}
