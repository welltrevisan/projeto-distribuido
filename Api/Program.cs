var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// 🔥 Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 🔥 HttpClient
builder.Services.AddHttpClient();

// 🔥 CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

app.UseCors("AllowAll");

// 🔥 HABILITADO SEM IF
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();