var builder = WebApplication.CreateBuilder(args);

// Register our background worker
builder.Services.AddHostedService<TweetAudit.Background.AuditWorker>();

var app = builder.Build();

app.Run();
