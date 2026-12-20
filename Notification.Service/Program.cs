using MassTransit;
using Notification.Service;
using Notification.Service.Consumers;
using Notification.Service.Email;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddHostedService<Worker>();

builder.Services.Configure<SmtpOptions>(
    builder.Configuration.GetSection(SmtpOptions.SectionName));

builder.Services.AddScoped<IEmailSender, SmtpEmailSender>();

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<TaskAssignedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        var rabbitMqConfig = builder.Configuration.GetSection("RabbitMQ");

        cfg.Host(
            rabbitMqConfig["Host"] ?? "localhost",
            rabbitMqConfig["VirtualHost"] ?? "/",
            h =>
            {
                h.Username(rabbitMqConfig["Username"] ?? "guest");
                h.Password(rabbitMqConfig["Password"] ?? "guest");
            });

        cfg.ConfigureEndpoints(context);
    });
});

var host = builder.Build();
host.Run();
