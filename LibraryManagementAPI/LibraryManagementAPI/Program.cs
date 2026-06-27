using LibraryManagementAPI.BAL.Interface;
using LibraryManagementAPI.BAL.Services;
using LibraryManagementAPI.DAL;
using LibraryManagementAPI.DAL.Interface;
using LibraryManagementAPI.DAL.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:3002")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

builder.Services.AddScoped<IUsersRepo, UsersRepo>();
builder.Services.AddScoped<IStudentsRepo, StudentsRepo>();
builder.Services.AddScoped<IBooksRepo, BooksRepo>();

builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IStudentsService, StudentsService>();
builder.Services.AddScoped<IBooksService, BooksService>();


var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString)
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
