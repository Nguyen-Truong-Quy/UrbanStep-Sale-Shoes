using Microsoft.EntityFrameworkCore;
using UrbanStep.Application.Abstractions.AI;
using UrbanStep.Application.Interface1.Common;
using UrbanStep.Extensions;
using UrbanStep.Infrastructure;
using UrbanStep.Infrastructure.Persistence;
using UrbanStep.Application.Abstractions.AI;
using UrbanStep.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);


//DependencyInjection

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c => 
    c.AddServer(new Microsoft.OpenApi.Models.OpenApiServer
    {
        Url = "http://localhost:5000",
        Description = "Local Development Server"
    })
);

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.ConfigureAutoMapper();

builder.Services.AddApplicationUseCase();
builder.Services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            // Thay đổi cổng 5173 nếu Vite của bạn chạy cổng khác
            policy.WithOrigins("http://localhost:5173") 
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseStaticFiles();

// MiddleWare
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

}

app.MapGet("/api/ai", async (string q, IAiService ai, CancellationToken ct) =>
{
    var result = await ai.GenerateAsync(
           new AiRequest(
            Prompt: q,
            Temperature: 0.7f,
            MaxOutputTokens: 300
        ),
           ct
       );
    return Results.Ok(new { ans = result.Text });
});

app.UseHttpsRedirection();

app.UseCors("AllowReactApp");

app.UseAuthorization();
// Tự apply migration khi khởi động (tiện dev)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.MapControllers();



app.Run();
