using Microsoft.Extensions.Hosting;
using System.Net.NetworkInformation;

namespace Infrastructure.Persistence;

public static class PersistenceInitializer
{
    public static async Task InitializeAsync(IServiceProvider serviceProvider, IHostEnvironment env, CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(serviceProvider);
        ArgumentNullException.ThrowIfNull(env);

        if (env.IsDevelopment())
        {

        }
        else
        {

        }
    }

}

