using Asp.Versioning;
using CartService.Api;
using CartService.DAL;
using LiteDB;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Layers
builder.Services.AddSingleton<ILiteDatabase>(_ => new LiteDatabase(builder.Configuration.GetConnectionString("CartService")));
builder.Services.AddSingleton<ICartRepository, CartRepository>();
builder.Services.AddSingleton<CartService.BLL.CartService>();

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
        document.Info.Title = "Cart API";
        document.Info.Description = "Shopping carts of the online store. A cart is identified by a key chosen by the client.";
        return Task.CompletedTask;
    }));

var app = builder.Build();

app.UseExceptionHandler();
app.MapControllers();

// One OpenAPI document per API version: /openapi/v1.json, /openapi/v2.json. UI: /scalar
app.MapOpenApi().WithDocumentPerVersion();
app.MapScalarApiReference(o => o.AddDocuments(app.DescribeApiVersions().Select(v => v.GroupName)));

app.Run();

public partial class Program;
