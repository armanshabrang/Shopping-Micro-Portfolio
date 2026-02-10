var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Add Swagger Services
builder.Services.AddEndpointsApiExplorer(); // Support Endpoints
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Catalog.Api", Version = "V1", Description = "Catalog API" });
});           // Create Swagger Document

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();       // Activate Swagger
    app.UseSwaggerUI();     //Activate Swagger UI

}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
