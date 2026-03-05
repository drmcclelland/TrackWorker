using TrackWorker.Services;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<WorkerService>();

builder.Services.AddHttpClient<IAthleticService, AthleticService>();
builder.Services.AddSingleton<ITrackDbService, TrackDbService>();

var host = builder.Build();
host.Run();
