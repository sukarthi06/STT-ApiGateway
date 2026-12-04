namespace Gateway.Api.Extensions;

public static class CacheExtensions
{
    // API responses can hold patient data, so the browser must not keep a copy.
    public static IApplicationBuilder UseNoStoreForApi(this IApplicationBuilder app) =>
        app.Use((context, next) =>
        {
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                // Set just before sending, so it replaces whatever the service sent.
                context.Response.OnStarting(() =>
                {
                    context.Response.Headers.CacheControl = "no-store";
                    return Task.CompletedTask;
                });
            }

            return next(context);
        });
}