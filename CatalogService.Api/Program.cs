using Asp.Versioning;
using CatalogService.Api;
using CatalogService.Application;
using CatalogService.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Layers
builder.Services.AddDbContext<CatalogDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("Catalog")));
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<CategoryService>();
builder.Services.AddScoped<ProductService>();

// Web API
builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ArgumentExceptionHandler>();
builder.Services
    .AddApiVersioning(o =>
    {
        o.DefaultApiVersion = new ApiVersion(1);
        o.ApiVersionReader = new UrlSegmentApiVersionReader(); // the version is part of the URL: /api/v1/...
        o.ReportApiVersions = true;                            // "api-supported-versions" response header
    })
    .AddMvc()
    .AddApiExplorer(o =>
    {
        o.GroupNameFormat = "'v'V";          // endpoints of version N go into the "vN" document
        o.SubstituteApiVersionInUrl = true;  // the document shows /api/v1/..., not /api/v{version}/...
    })
    .AddOpenApi(o => o.Document.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "Catalog API";
        document.Info.Description = "Categories and products of the online store.";
        return Task.CompletedTask;
    }));

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();

// One OpenAPI document per API version: /openapi/v1.json. UI: /scalar
app.MapOpenApi().WithDocumentPerVersion();
app.MapScalarApiReference(o => o.AddDocuments(app.DescribeApiVersions().Select(v => v.GroupName)));

// A demo app: create the database on start-up instead of using migrations.
using (var scope = app.Services.CreateScope())
    scope.ServiceProvider.GetRequiredService<CatalogDbContext>().Database.EnsureCreated();

app.Run();

public partial class Program;
