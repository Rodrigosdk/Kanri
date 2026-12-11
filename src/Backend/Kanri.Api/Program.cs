using System.Globalization;
using System.Text.Json.Serialization;
using Kanri.Api.Converters;
using Kanri.Api.Filters;
using Kanri.Api.Logging;
using Kanri.Api.Observability;
using Kanri.Api.Security;
using Kanri.Application;
using Kanri.Exception;
using Kanri.Exception.Exception.Errors;
using Kanri.Infrastructure;
using Kanri.Infrastructure.DataAccess.Migrations;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

const long maxRequestBodySizeInBytes = 64 * 1024;
builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = maxRequestBodySizeInBytes);

builder.AddObservability();
builder.Services.AddRequestLogging();

builder.Services.AddControllers(options => options.Filters.Add<ExceptionFilter>())
    .ConfigureApiBehaviorOptions(options =>
    {
        // Corpo JSON que não pôde ser lido (sintaxe, tipo errado, campo desconhecido, corpo vazio)
        options.InvalidModelStateResponseFactory = context => new BadRequestObjectResult(ExceptionFilter.Body(
            context.HttpContext, RequestErrors.RequestMalformed, [ResourcesMessageException.REQUEST_MALFORMED]));
        // 404/415 gerados pelo MVC saem sem corpo e recebem o formato do Kanri no UseErrorPages
        options.SuppressMapClientErrors = true;
    })
    .AddJsonOptions(options =>
    {
        // Campo desconhecido no corpo é erro (400), não é ignorado em silêncio
        options.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow;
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
    options.ApplyCurrentCultureToResponseHeaders = true;
});

builder.Services.AddRouting(options => options.LowercaseUrls = true);

var app = builder.Build();

// Ordem: o cabeçalho de correlação e o log de requisições envolvem o tratamento de erros,
// para que o status final (inclusive 500) apareça no log e o X-Trace-Id vá em toda resposta.
// O idioma vem antes das páginas de erro, para que elas também saiam traduzidas.
app.UseCorrelationIdHeader();
app.UseHttpLogging();
app.UseRequestLocalization();
app.UseErrorPages();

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
