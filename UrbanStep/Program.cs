using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using UrbanStep.Application.Abstractions.AI;
using UrbanStep.Application.Interface.Common;
using UrbanStep.Application.Interface.Upload_File;
using UrbanStep.Application.UseCaseDTO.EmailDTO;
using UrbanStep.Infrastructure;
using UrbanStep.Infrastructure.Persistence;
using UrbanStep.Infrastructure.Repositories;
using UrbanStep.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddProblemDetails();

// 1. Config Swagger
builder.Services.AddSwaggerGen(option =>
{
    option.SwaggerDoc("v1", new OpenApiInfo { Title = "UrbanStep API", Version = "v1" });

    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        In = ParameterLocation.Header,
        Description = "Vui lòng nhập Token vào ô bên dưới. Ví dụ: 'Bearer eyJhbGci...'",
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        BearerFormat = "JWT",
        Scheme = "Bearer"
    });

    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type=ReferenceType.SecurityScheme, Id="Bearer" }
            },
            new string[]{}
        }
    });
});


// 2. Đăng ký Infrastructure 
// (Hàm này giờ đã bao gồm cả DB, JWT Authentication, VNPAY, AI...)
builder.Services.AddInfrastructure(builder.Configuration);


// 3. Đăng ký UseCases
builder.Services.AddApplicationUseCase();

// 4. Đăng ký Repository Generic
builder.Services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));

// 5. Config CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// Ví dụ trong Program.cs (.NET 6/7/8)
builder.Services.Configure<UploadOptions>(builder.Configuration.GetSection("UploadOptions"));


var app = builder.Build();

// --- Middleware Pipeline ---

app.UseStaticFiles();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseCors("AllowReactApp");

// Kích hoạt Authentication & Authorization
app.UseAuthentication();

app.UseAuthorization();

// Test AI API
app.MapGet("/api/ai", async (string q, IAiService ai, CancellationToken ct) =>
{
    var result = await ai.GenerateAsync(
            new AiRequest(Prompt: q, Temperature: 0.7f, MaxOutputTokens: 300),
            ct
        );
    return Results.Ok(new { ans = result.Text });
});

app.MapControllers();

// Auto Migration
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    try
    {
        await db.Database.MigrateAsync();
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Database migration failed.");
    }
}

app.Run();
