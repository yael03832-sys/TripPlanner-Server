using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using TripPlanner.Api.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Controllers. ה-enum יוצג כמילה (למשל "Active") ולא כמספר (0)
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });

// 2. Swagger - דף שבו בודקים את ה-API בדפדפן
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. מסד הנתונים: SQL Server, והכתובת שלו נלקחת מ-appsettings.json
builder.Services.AddDbContext<TripPlannerContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. CORS - מאפשר ללקוח Angular (פורט 4200) לדבר עם השרת (פורט אחר)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularPolicy", policy =>
        policy.SetIsOriginAllowed(origin => new Uri(origin).IsLoopback)
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AngularPolicy");
app.MapControllers();
app.Run();

