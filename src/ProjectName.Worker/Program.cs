using ProjectName.Worker;
using Credo.JCS.Extension.Services;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((hostContext, services) =>
    {
        //var configuration = hostContext.Configuration;

        services.AddWindowsService(options => { });
        services.AddHostedService<WorkerFirst>();
        services.AddHostedService<WorkerSecond>();
        services.AddJobService(hostContext.Configuration);
        services.AddTransient<IJobService, JobService>();

    })
    .Build();

await host.RunAsync();
