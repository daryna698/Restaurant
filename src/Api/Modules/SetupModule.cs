using Api.Modules.Errors;

namespace Api.Modules;

public static class SetupModule
{
    public static void SetupServices(this IServiceCollection services)
    {
        services.AddControllers(options =>
            options.Filters.Add<ValidationExceptionFilter>());

        services.AddCors();
    }
}