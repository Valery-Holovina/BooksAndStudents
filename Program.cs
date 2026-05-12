//dotnet new webapp -n MyWebApp && cd MyWebApp && code .

//dotnet add package Microsoft.EntityFrameworkCore && dotnet add package Microsoft.EntityFrameworkCore.Design && dotnet add package Npgsql.EntityFrameworkCore.PostgreSQL && dotnet tool install --global dotnet-ef
//dotnet ef migrations add InitialCreate
//dotnet ef database update




// no table fro student is created check dbset and migartion connection student got after frirst connection
using di_app.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorPages();

//Dependency Injection (DI)
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddDbContext<BooksContext>();
builder.Services.AddControllers();


builder.Services.AddScoped<IStudentService, StudentService>();
builder.Services.AddDbContext<StudentsContext>();
builder.Services.AddControllers();


var app = builder.Build();


if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapControllers();

app.MapStaticAssets();
app.MapRazorPages()
   .WithStaticAssets();

app.Run();
