using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.AspNetCore.Mvc.Versioning;
using Microsoft.Extensions.Options;
using Web_Api_Versioning;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddApiVersioning(options =>
{
    //Default versioning is via QueryString
    // Default version = 1.0
    options.DefaultApiVersion = new ApiVersion(1, 0);

    // Use default if client doesn’t specify any version
    options.AssumeDefaultVersionWhenUnspecified = true;

    // Adds response headers: "api-supported-versions" & "api-deprecated-versions"
    options.ReportApiVersions = true;

    // 🔹 Precedence order for version readers:
    // 1. URL Segment  (highest priority)
    // 2. Query String (?api-version=)
    // 3. Header (x-api-version)
    // 4. Media Type (content-type: application/json; v=2.0)
    options.ApiVersionReader = ApiVersionReader.Combine(
        new UrlSegmentApiVersionReader(),                 // /api/v1/country
        new QueryStringApiVersionReader("api-version"),   // /api/country?api-version=2.0
        new HeaderApiVersionReader("x-api-version"),      // x-api-version: 2.0
        new MediaTypeApiVersionReader("v")                // Content-Type: application/json; v=2.0
    );
});
builder.Services.AddVersionedApiExplorer(options =>
{
    options.GroupNameFormat = "'v'VVV";
    options.SubstituteApiVersionInUrl = true;
});
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.ConfigureOptions<ConfigureSwaggerOptions>();

var app = builder.Build();
var versionDescriptionProvider = app.Services.GetRequiredService<IApiVersionDescriptionProvider>();
// Configure the HTTP request pipeline.

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        foreach (var description in versionDescriptionProvider.ApiVersionDescriptions)
            options.SwaggerEndpoint($"/swagger/{description.GroupName}/swagger.json", description.GroupName.ToUpperInvariant());
    });

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();

