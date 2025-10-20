using Microsoft.EntityFrameworkCore;
using FourthCourseTaskPart2.Data;
using FourthCourseTaskPart2.Data.Entities;
using FourthCourseTaskPart2.Infrastructure.Repositories.Abstractions;
using FourthCourseTaskPart2.Infrastructure.Repositories.Implementations;
using FourthCourseTaskPart2.Infrastructure.Services.Abstractions;
using FourthCourseTaskPart2.Infrastructure.Services.Implementations;

namespace FourthCourseTaskPart2
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.

            builder.Services.AddControllers();
            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen();
            builder.Services.AddDbContext<LibraryContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<IRepositoryBase<Author>, RepositoryBase<Author>>();
            builder.Services.AddScoped<IRepositoryBase<Book>, RepositoryBase<Book>>();
            builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
            builder.Services.AddScoped<IBookRepository, BookRepository>();
            builder.Services.AddScoped<IAuthorService, AuthorService>();
            builder.Services.AddScoped<IBookService, BookService>();

            var app = builder.Build();
            using (var scope = app.Services.CreateScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<LibraryContext>();
                context.Database.Migrate(); 
            }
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
}
