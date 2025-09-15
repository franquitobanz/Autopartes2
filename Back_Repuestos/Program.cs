using Back_Repuestos.Data;
using Back_Repuestos.Modelos;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<AppDbContext>(options => options.UseMySql(
    builder.Configuration.GetConnectionString("DefaultConnection"),
    new MySqlServerVersion(new Version(9, 3, 0))));

//Configurar CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("CorsAngular",
        policy => policy
            .WithOrigins("http://localhost:4200") //Url del angular ojo
            .AllowAnyMethod()
            .AllowAnyHeader()
    );
});
// Add services to the container.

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
app.UseCors("CorsAngular");
//app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
