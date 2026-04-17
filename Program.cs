using AddToTrelloInboxBot;
using AddToTrelloInboxBot.Application.Interfaces;
using AddToTrelloInboxBot.Application.Services;
using AddToTrelloInboxBot.Domain.Interfaces;
using AddToTrelloInboxBot.Infrastructure.Data;
using AddToTrelloInboxBot.Infrastructure.Email;
using AddToTrelloInboxBot.Infrastructure.Telegram;
using Microsoft.EntityFrameworkCore;

var builder = Host.CreateApplicationBuilder(args);

// Hosting
builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "AddToTrelloInboxBot";
});
builder.Services.AddSystemd();

// Configuration
builder.Services.Configure<BotSettings>(builder.Configuration.GetSection("Telegram"));
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("Brevo"));

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<IChatSessionRepository, EfChatSessionRepository>();
builder.Services.AddScoped<IEmailSender, MailKitEmailSender>();
builder.Services.AddScoped<ITrelloInboxService, TrelloInboxService>();
builder.Services.AddSingleton<IBotService, TelegramBotService>();

builder.Services.AddHostedService<Worker>();

var host = builder.Build();

// Ensure database is migrated
using (var scope = host.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<AppDbContext>();
    var environment = services.GetRequiredService<IHostEnvironment>();

    if (environment.IsDevelopment())
    {
        await db.Database.MigrateAsync();
    }
}

await host.RunAsync();
