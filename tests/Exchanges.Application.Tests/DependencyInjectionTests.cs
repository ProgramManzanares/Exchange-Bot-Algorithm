using Exchanges.Application;
using Microsoft.Extensions.DependencyInjection;

namespace Exchanges.Application.Tests;

public class DependencyInjectionTests
{
    [Fact]
    public void AddApplication_RegistersApplicationServices()
    {
        var services = new ServiceCollection();

        var result = services.AddApplication();

        Assert.Same(services, result);
    }
}
