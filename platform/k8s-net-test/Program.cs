using k8s_net_test;
using Microsoft.EntityFrameworkCore;
using Prometheus;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<TestContext>(opt => opt.UseNpgsql(builder.Configuration.GetConnectionString("defaultConnection")));
builder.Services.AddScoped<TestContext>();
var app = builder.Build();

app.UseRouting();
app.UseHttpMetrics();
app.MapMetrics();

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
