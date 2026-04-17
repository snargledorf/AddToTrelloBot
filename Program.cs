using AddToTrelloInboxBot;
using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Application.Services;
using AddToTrelloInboxBot.Application.Strategies;
using AddToTrelloInboxBot.Domain.Interfaces;
using AddToTrelloInboxBot.Infrastructure.Data;
using AddToTrelloInboxBot.Infrastructure.Email;
using AddToTrelloInboxBot.Infrastructure.Telegram;
using Microsoft.EntityFrameworkCore;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

// Hosting
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "AddToTrelloBot";
});
builder.Services.AddSystemd();

// Configuration
builder.Services.Configure<BotSettings>(builder.Configuration.GetSection("Telegram"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Brevo"));

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Infrastructure (Singleton)
builder.Services.AddSingleton<TelegramBotClientWrapper>();
builder.Services.AddSingleton<IBotClient>(sp => sp.GetRequiredService<TelegramBotClientWrapper>());
builder.Services.AddSingleton<IBotUpdateReader>(sp => sp.GetRequiredService<TelegramBotClientWrapper>());

// Application Services (Singleton)
builder.Services.AddSingleton<ITrelloBoardService, TrelloBoardService>();
builder.Services.AddSingleton<IMessageParser, MessageParser>();

// Unit of Work (Scoped)
builder.Services.AddScoped<ITrelloBoardProcessor, TrelloBoardProcessor>();

// Strategies (Scoped)
builder.Services.AddScoped<IUpdateStrategy, StartCommandStrategy>();
builder.Services.AddScoped<IUpdateStrategy, SetBoardEmailStrategy>();
builder.Services.AddScoped<IUpdateStrategy, UnconfiguredSessionStrategy>();
builder.Services.AddScoped<IUpdateStrategy, ForwardToTrelloStrategy>();

// Dependencies (Scoped)
builder.Services.AddScoped<IChatSessionRepository, EfChatSessionRepository>();
builder.Services.AddScoped<IEmailSender, MailKitEmailSender>();

builder.Services.AddHostedService<Worker>();

IHost host = builder.Build();

if (builder.Environment.IsDevelopment())
{
    // Ensure database is migrated
    using IServiceScope scope = host.Services.CreateScope();
    IServiceProvider services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

await host.RunAsync();
