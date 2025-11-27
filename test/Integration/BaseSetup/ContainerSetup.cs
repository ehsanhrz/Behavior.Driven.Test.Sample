using Testcontainers.MsSql;
using Testcontainers.Redis;

namespace Integration.BaseSetup;

public static class ContainerSetup
{
    public static RedisContainer CreateRedisContainer(string imageName = "redis:latest",
        string containerName = "redis-integration-test" , int port = 6379)
    {
        containerName += Guid.NewGuid();
        var container = new RedisBuilder()
            .WithImage(imageName)
            .WithCleanUp(true)
            .WithName(containerName)
            .WithPortBinding(port, true)
            .Build();

        container.StartAsync().Wait();

        return container;
    }

    public static MsSqlContainer CreateMsSqlContainer()
    {
        var container = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-CU10-ubuntu-22.04")
            .Build();

        container.StartAsync().Wait();

        return container;
    }
}