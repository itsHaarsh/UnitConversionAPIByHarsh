// Harsh: entry point — wiring up DI, Swagger, and CORS.
// Keeping it flat (no Startup.cs split) since the project is small enough that
// one file is easier to scan than two.

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new()
    {
        Title       = "UnitFlow — Unit Conversion API",
        Version     = "v1",
        Description = "Convert values between units of measurement. Built by Harsh Pawar.",
    });
});

// Harsh: scoped is fine here — ConversionService is stateless (all data is static),
// but scoped keeps it consistent with how we'd wire it if it ever hit a DB.
builder.Services.AddScoped<UnitConversion.API.Services.IConversionService,
                           UnitConversion.API.Services.ConversionService>();

// Harsh: CORS only needed in dev since Vite proxies /api in production builds
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReact", policy =>
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod());
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "UnitFlow API v1"));
}

app.UseCors("AllowReact");
app.UseAuthorization();
app.MapControllers();
app.Run();
