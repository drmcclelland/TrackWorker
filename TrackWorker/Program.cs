var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.AddHttpClient<IAthleticService, AthleticService>();
builder.Services.AddSingleton<ITrackDbService, TrackDbService>();
builder.Services.AddSingleton<ITrackDownloadService, TrackDownloadService>();

var host = builder.Build();
host.Run();
