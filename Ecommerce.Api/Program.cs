using Ecommerce.Api.Contracts;
using Ecommerce.Api.Entities;
using Ecommerce.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace Ecommerce.Api;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        
        builder.Services.AddControllers();

        // DbContext به صورت Scoped (پیش‌فرض AddDbContext)
        builder.Services.AddDbContext<EcommerceDbContext>(opt =>
            opt.UseInMemoryDatabase("EcommerceDb"));

        // سرویس وابسته به DbContext هم باید Scoped باشد
        builder.Services.AddScoped<IBaseService<Product>, ProductService>();
        // یا اگر عمداً می‌خواهید هر بار نمونه جدید بسازید:
        // builder.Services.AddTransient<IBaseService<Product>, ProductService>();

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        var app = builder.Build();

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