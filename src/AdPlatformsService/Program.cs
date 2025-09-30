var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// DI registrations
builder.Services.AddSingleton<AdPlatformsService.Contracts.Abstractions.IPathNormalizer, AdPlatformsService.Infrastructure.Normalization.PathNormalizer>();
builder.Services.AddSingleton<AdPlatformsService.Contracts.Abstractions.IFileParser, AdPlatformsService.Infrastructure.Parsers.FileParser>();
builder.Services.AddSingleton<AdPlatformsService.Contracts.Abstractions.IPlatformsStore, AdPlatformsService.Infrastructure.Storage.InMemoryPlatformsStore>();
builder.Services.AddSingleton<AdPlatformsService.Contracts.Abstractions.ISearchService, AdPlatformsService.Application.Services.SearchService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
