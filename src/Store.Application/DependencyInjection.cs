using Microsoft.Extensions.DependencyInjection;
using Store.Application.Orders;

namespace Store.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<PlaceOrderHandler>();
        return services;
    }
}
