using BulletinBoardApi.Services;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowLocal", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
    }); builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// register JSON-backed repo as singleton
builder.Services.AddSingleton<IAdRepository, JsonAdRepository>(sp =>
{
    var env = sp.GetRequiredService<IHostEnvironment>();
    var dataPath = Path.Combine(env.ContentRootPath, "Data", "ads.json");
    return new JsonAdRepository(dataPath);
});

var app = builder.Build();

app.UseCors("AllowLocal");
if (app.Environment.IsDevelopment()) { app.UseSwagger(); app.UseSwaggerUI(); }

app.UseRouting();
app.UseAuthorization();
app.MapControllers();
app.Run();

