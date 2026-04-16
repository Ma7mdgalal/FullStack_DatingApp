using Infrastructure.Extensions;
using Presentation.Middleware;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddSwaggerGen();

// Configure DbContext
builder.Services.ConfigureDbContext(builder.Configuration);

// register repositories
builder.Services.ConfigureRepositories();


var app = builder.Build();
app.UseMiddleware<GlobalException>();
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
