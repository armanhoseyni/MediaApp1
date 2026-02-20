using MediaApp.Application.Common.Behaviors;
using FluentValidation;
using MediatR;

namespace MediaApp.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(
        this IServiceCollection services)
    {
        var applicationAssembly = typeof(
            MediaApp.Application.Features.Media.Commands
            .UploadMedia.UploadMediaCommand).Assembly;

        // MediatR — scans Application assembly for all Handlers
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(applicationAssembly);

            // pipeline order matters:
            // 1. Logging wraps everything
            // 2. Validation runs before handler
            cfg.AddBehavior(
                typeof(IPipelineBehavior<,>),
                typeof(LoggingBehavior<,>));

            cfg.AddBehavior(
                typeof(IPipelineBehavior<,>),
                typeof(ValidationBehavior<,>));
        });

        // FluentValidation — scans Application assembly for all Validators
        services.AddValidatorsFromAssembly(applicationAssembly);

        // AutoMapper — scans Application assembly for all Profiles
        services.AddAutoMapper(applicationAssembly);

        return services;
    }
}