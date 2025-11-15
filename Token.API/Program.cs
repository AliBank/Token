using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Token.API.Settings;
using Token.API.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<TokenSettings>(builder.Configuration.GetSection("TokenSettings"));

builder.Services.AddHttpClient("TokenClient");

builder.Services.AddSingleton<ITokenManager, TokenManager>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
