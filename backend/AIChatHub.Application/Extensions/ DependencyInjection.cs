using AIChatHub.Application.Features.Chat.Contracts;
using AIChatHub.Application.Features.Chat.Services;
using Microsoft.Extensions.DependencyInjection;

namespace AIChatHub.Application.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IChatApplicationService, ChatApplicationService>();

        return services;
    }
}