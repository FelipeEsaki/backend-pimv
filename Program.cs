using AcademicEventAPI.Repositories;
using AcademicEventAPI.Services;
using AcademicEventAPI.Services.Interfaces;
using AcademicEventAPI.Exceptions;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddNewtonsoftJson();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSingleton<FakeDatabase>();
builder.Services.AddSingleton<IFileRepository, FileRepository>();
builder.Services.AddSingleton<DataSeeder>();
builder.Services.AddSingleton<AcademicEventAPI.Helpers.CertificateGenerator>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IParticipantService, ParticipantService>();
builder.Services.AddScoped<IRegistrationService, RegistrationService>();
builder.Services.AddScoped<ICertificateService, CertificateService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var seeder = scope.ServiceProvider.GetRequiredService<DataSeeder>();
    seeder.Seed();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

if (app.Environment.IsDevelopment())
{
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();