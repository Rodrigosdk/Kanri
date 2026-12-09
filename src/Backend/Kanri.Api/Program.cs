using System.Globalization;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Kanri.Api.Converters;
using Kanri.Api.Filters;
using Kanri.Api.Logging;
using Kanri.Api.Observability;
using Kanri.Api.Security;
using Kanri.Application;
using Kanri.Communication.Responses;
using Kanri.Exception.Exception.Errors;
using Kanri.Exception;
using Kanri.Infrastructure.DataAccess.Migrations;
using Kanri.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

const long maxRequestBodySizeInBytes = 64 * 1024;
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxRequestBodySizeInBytes);

builder.AddObservability();
builder.Services.AddRequestLogging();
builder.Services.AddProblemDetails();

builder.Services.AddControllers(options => options.Filters.Add<ExceptionFilter>())
    // JSON malformado ou campo com tipo errado: o [ApiController] responde antes de chegar ao controller
    .ConfigureApiBehaviorOptions(options => options.InvalidModelStateResponseFactory = context =>
    {
        var errors = context.ModelState.Values
            .SelectMany(entry => entry.Errors)
            .Select(error => error.ErrorMessage)
            .Where(message => !string.IsNullOrWhiteSpace(message))
            .Distinct()
            .ToList();

        var body = new ResponseErrorJson
        {
            Code = RequestErrors.RequestMalformed,
            Errors = errors.Count > 0 ? errors : [ResourcesMessageException.INVALID_REQUEST],
            TraceId = CorrelationId.Get(context.HttpContext)
        };

        return new BadRequestObjectResult(body);
    })
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new StringConverter());
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    });
builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer<BearerSecurityTransformer>();
    options.AddOperationTransformer<BearerSecurityTransformer>();
});

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddApplication();
builder.Services.AddJwtAuthentication();

builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    var supportedCultures = new List<CultureInfo>
    {
        new("pt-BR"),
        new("en")
    };

    options.DefaultRequestCulture = new RequestCulture("pt-BR");

    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;

    options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
});

builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

// Ordem: o cabeçalho de correlação e o log de requisições envolvem o tratamento de erros,
// para que o status final (inclusive 500) apareça no log e o X-Trace-Id vá em toda resposta
app.UseCorrelationIdHeader();
app.UseHttpLogging();
// Exceções fora dos controllers (middlewares) e status sem corpo (404 de rota, 405...).
// As exceções dos controllers são tratadas pelo ExceptionFilter.
app.UseExceptionHandler();
app.UseStatusCodePages();

app.UseRequestLocalization();

if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "Kanri API"));
    app.MapGet("/", () => Results.Redirect("/swagger")).ExcludeFromDescription().AllowAnonymous();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health").AllowAnonymous();

if (!app.Environment.IsProduction())
{
    await ExecuteMigrationsAsync();
}

app.Run();

async Task ExecuteMigrationsAsync()
{
    await using var scope = app.Services.CreateAsyncScope();

    await DatabaseMigration.ExecuteMigrationsAsync(scope.ServiceProvider);
}

public partial class Program
{
}
