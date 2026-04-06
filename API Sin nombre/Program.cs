using OperationalManagement.Logger;
using OperationalManagement.Mapper;
using RepoDb;
using RepositoryLayer;
using ServiceLayer;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ILoggerManager, LoggerManager>();

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddRepositoryLayer(builder.Configuration);
builder.Services.AddServiceLayer(builder.Configuration);

builder.Services.AddAutoMapper(config =>
{
    config.AddMaps(typeof(MappingProfiles));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        // Esto hace que Swagger sea la página de inicio (opcional)
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Api Sin Nombre");
        options.RoutePrefix = string.Empty;
    });
}

GlobalConfiguration
    .Setup()
    .UseSqlServer();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
