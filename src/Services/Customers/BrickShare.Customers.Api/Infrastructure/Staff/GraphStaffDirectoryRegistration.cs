using System;

using Azure.Identity;

using BrickShare.Customers.Domain;

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;

namespace BrickShare.Customers.Api.Infrastructure.Staff;

public static class GraphStaffDirectoryRegistration
{
    private const string GraphScope = "https://graph.microsoft.com/.default";

    public static IServiceCollection AddGraphStaffDirectory(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IStaffDirectory>(_ =>
        {
            var graph = new GraphServiceClient(new DefaultAzureCredential(), [GraphScope]);

            var options = new StaffDirectoryOptions(
                RequiredGuid(configuration, "StaffDirectory:ApiServicePrincipalId"),
                RequiredGuid(configuration, "StaffDirectory:AppRoleIds:Admin"),
                RequiredGuid(configuration, "StaffDirectory:AppRoleIds:Employee"));

            return new GraphStaffDirectory(graph, options);
        });

        return services;
    }

    private static Guid RequiredGuid(IConfiguration configuration, string key) =>
        Guid.TryParse(configuration[key], out var value)
            ? value
            : throw new InvalidOperationException($"The setting '{key}' must be a GUID.");
}