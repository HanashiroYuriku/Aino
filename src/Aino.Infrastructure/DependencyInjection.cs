using Aino.Application.Abstractions;
using Aino.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Aino.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        // langsung gagal dengan pesan jelas kalo connection string lupa diisi, daripada error aneh pas query pertama
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' belum diisi.");

        // provider MySQL resmi Oracle (MySql.EntityFrameworkCore). Gak perlu konek ke DB pas startup,
        // jadi app & `dotnet ef migrations add` tetap jalan walau MySQL belum nyala
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            options.UseMySQL(connectionString);
        });
        
        services.AddScoped<IDbTransactionManager, DbTransactionManager>();

        return services;
    }
}