
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

#if DEBUG
builder.Configuration.AddJsonFile("appsettings.Local.json", optional: true, reloadOnChange: true);
#endif

builder.CreateUmbracoBuilder()
    .AddBackOffice()
    .AddWebsite()
    .AddComposers()
    .Build();

WebApplication app = builder.Build();


await app.BootUmbracoAsync();

// Shows which environment / release Octopus deployed (values come from Octopus variables)
string deployEnv = app.Configuration["Deploy:Environment"] ?? "Local";
string deployRelease = app.Configuration["Deploy:Release"] ?? "dev-build";
app.Use(async (ctx, next) =>
{
    ctx.Response.Headers["X-Deploy-Environment"] = deployEnv;
    ctx.Response.Headers["X-Deploy-Release"] = deployRelease;
    if (ctx.Request.Path.Equals("/deploy-info", StringComparison.OrdinalIgnoreCase))
    {
        await ctx.Response.WriteAsJsonAsync(new
        {
            environment = deployEnv,
            release = deployRelease,
            machine = Environment.MachineName,
            startedUtc = System.Diagnostics.Process.GetCurrentProcess().StartTime.ToUniversalTime()
        });
        return;
    }
    await next();
});

app.UseUmbraco()
    .WithMiddleware(u =>
    {
        u.UseBackOffice();
        u.UseWebsite();
    })
    .WithEndpoints(u =>
    {
        u.UseBackOfficeEndpoints();
        u.UseWebsiteEndpoints();
    });

await app.RunAsync();
