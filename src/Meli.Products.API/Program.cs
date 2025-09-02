using FluentValidation;
using MediatR;
using Meli.Products.API.Features.Products.Mappings;
using Meli.Products.API.Infrastructure.Behaviors;
using Meli.Products.API.Infrastructure.HealthChecks;
using Meli.Products.API.Infrastructure.Middleware;
using Meli.Products.Data.Extensions;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.WriteIndented = false;
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
        options.JsonSerializerOptions.NumberHandling = JsonNumberHandling.AllowReadingFromString;
        options.JsonSerializerOptions.ReadCommentHandling = JsonCommentHandling.Skip;
    });

// Add MediatR with behaviors
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
    cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
});

// Add FluentValidation
builder.Services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());

// Add AutoMapper
builder.Services.AddAutoMapper(typeof(ProductMappingProfile));

// Add Data Layer services
builder.Services.AddDataServices(builder.Configuration);

// Add Exception Handling
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

// Add Health Checks
builder.Services.AddHealthChecks()
    .AddCheck<FileStorageHealthCheck>("file_storage")
    .AddCheck<DetailedHealthCheck>("system_metrics");

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("DevelopmentPolicy", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Meli Products API", 
        Version = "v1",
        Description = "API para catálogo de productos estilo MercadoLibre (solo lectura)",
        Contact = new Microsoft.OpenApi.Models.OpenApiContact
        {
            Name = "Meli Products Team",
            Email = "products@meli.com"
        }
    });
    
    // Include XML comments
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
    
    // Add examples and better documentation
    c.UseInlineDefinitionsForEnums();
    c.SchemaFilter<Meli.Products.API.Infrastructure.Swagger.SwaggerExamplesSchemaFilter>();
    
    // Add security scheme (for future use)
    c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
    {
        Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
        Name = "Authorization",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
// Add request logging middleware (before exception handling)
app.UseMiddleware<RequestLoggingMiddleware>();

app.UseExceptionHandler();

// Enable Swagger in Development and Production (for demo/testing purposes)
// In a real production environment, you might want to restrict this
if (app.Environment.IsDevelopment() || app.Environment.IsProduction())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Meli Products API v1");
        c.RoutePrefix = "swagger"; // Set Swagger UI at /swagger
        c.DocumentTitle = "Meli Products API";
        c.DefaultModelsExpandDepth(-1); // Hide models section
        c.DisplayRequestDuration();
        c.EnableDeepLinking();
        c.EnableFilter();
        c.ShowExtensions();
        c.EnableValidator();
    });
}

// Enable CORS for Development
if (app.Environment.IsDevelopment())
{
    app.UseCors("DevelopmentPolicy");
}

// Request logging middleware already added above

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

// Map Health Checks
app.MapHealthChecks("/health");

app.Run();

// Make Program class accessible for integration tests
public partial class Program { }