using Hangfire;
using Testcontainers.MsSql;
using POC_Hangfire;
using Microsoft.EntityFrameworkCore;
using System.Transactions;

var builder = WebApplication.CreateBuilder(args);

// Register testcontainer
var container = new MsSqlBuilder()
                .WithPortBinding(123, 1433)
                .Build();

await container.StartAsync();
var connectionStr = container.GetConnectionString();

// add hangfire services
builder.Services.AddHangfire(config =>
    config.UseSqlServerStorage(connectionStr));
// add hangfire server
builder.Services.AddHangfireServer(); //TODO: see if I can move this to a seperate project

// configure entity framework
builder.Services.AddDbContext<MyDbContext>(options =>
       options.UseSqlServer(connectionStr));

var app = builder.Build();

app.UseHttpsRedirection();

// endpoint that triggers a background job
app.MapGet("/test", (IBackgroundJobClient backgroundJobClient) =>
{
    // Enqueue a background job
    backgroundJobClient.Enqueue(() => MyAsyncJob.Execute(false));
    return Results.Ok("Job triggered!");
});

app.MapGet("/exception", (IBackgroundJobClient backgroundJobClient) =>
{
    // Enqueue a background job
    backgroundJobClient.Enqueue(() => MyAsyncJob.Execute(true));
    return Results.Ok("Job triggered!");
});

app.MapGet("/transaction", (IBackgroundJobClient backgroundJobClient, MyDbContext dbContext, bool fail) =>
{
    using (var scope = new TransactionScope(TransactionScopeAsyncFlowOption.Enabled))
    {
        try
        {
            dbContext.MyEntities.Add(new MyEntity { Name = "bla" });

            dbContext.SaveChanges();
            // Enqueue a background job
            backgroundJobClient.Enqueue(() => MyAsyncJob.Execute(false));

            if (fail)
                throw new Exception("exception before commit");

            scope.Complete();
        }
        catch (Exception)
        {
            return Results.Ok("Request failed");
        }
    }
    return Results.Ok("Job triggered!");
});

app.UseHangfireDashboard();

using (var context = new MyDbContext(builder.Services.BuildServiceProvider()
    .GetRequiredService<DbContextOptions<MyDbContext>>()))
{
    context.Database.EnsureCreated();
    await context.Database.MigrateAsync();
}

await app.RunAsync();

await container.StopAsync();