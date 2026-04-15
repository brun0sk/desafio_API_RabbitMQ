using DataBaseConnect;
using MySqlConnector;
using System.Data.Common;
using WebApplication2.src.Database;

class Program
{
    static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        string connectionString = builder.Configuration.GetConnectionString("Default")!;

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new Exception("Could not find the 'DefaultConnection' string in appsettings.json!");
        }

        builder.Services.AddScoped<DbConnection>(sp =>
            new MySqlConnection(connectionString));

        builder.Services.AddScoped<LicitacaoRepository>();

        builder.Services.AddControllers();
        // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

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
    }
}
