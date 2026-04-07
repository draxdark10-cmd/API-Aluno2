using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;


var builder = WebApplication.CreateBuilder(args);
//DbContext
builder.Services.AddDbContext<appDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));//------------------Aqui

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();//aqui
builder.Services.AddSwaggerGen();//aqui


// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();//------------------Aqui
    app.UseSwaggerUI();//------------------Aqui
}


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
