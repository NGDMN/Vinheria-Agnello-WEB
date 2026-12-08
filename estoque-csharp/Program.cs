using System.Globalization;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Vinheria.Estoque.Data;
using Vinheria.Estoque.Repositories;

var builder = WebApplication.CreateBuilder(args);

// A connection string vem de user-secrets (desenvolvimento) ou de variavel de ambiente.
// Nunca fica em appsettings.json: ver README.md.
var connectionString = builder.Configuration.GetConnectionString("Vinheria");
if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "Connection string 'Vinheria' nao configurada. Rode: dotnet user-secrets set \"ConnectionStrings:Vinheria\" \"<connection string>\" (veja o README.md).");
}

builder.Services.AddControllersWithViews(opcoes =>
{
    // Exige token antiforgery em todo POST/PUT/DELETE (protecao contra CSRF).
    opcoes.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Mensagens de erro de binding em portugues.
    var mensagens = opcoes.ModelBindingMessageProvider;
    mensagens.SetValueMustNotBeNullAccessor(_ => "Preencha este campo.");
    mensagens.SetValueIsInvalidAccessor(valor => $"O valor '{valor}' não é válido.");
    mensagens.SetAttemptedValueIsInvalidAccessor((valor, campo) => $"O valor '{valor}' não é válido para {campo}.");
    mensagens.SetValueMustBeANumberAccessor(campo => $"Informe um número válido em {campo}.");
    mensagens.SetMissingBindRequiredValueAccessor(campo => $"Informe {campo}.");
});

builder.Services.AddDbContext<EstoqueContext>(opcoes =>
    opcoes.UseSqlServer(connectionString, sql =>
        // O Azure SQL serverless "dorme" quando ocioso: a primeira conexao pode falhar e precisa de nova tentativa.
        sql.EnableRetryOnFailure(maxRetryCount: 5, maxRetryDelay: TimeSpan.FromSeconds(15), errorNumbersToAdd: null)));

builder.Services.AddScoped<IVinhoRepository, VinhoRepository>();

var app = builder.Build();

// Pagina de erro detalhada (stack trace) so em Development: o WebApplication ja a habilita
// nesse ambiente. Fora dele, o usuario ve apenas a pagina de erro generica.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Vinhos/Erro");
    app.UseHsts();
    app.UseHttpsRedirection();
}

// Formato brasileiro: aceita "159,90" nos formularios e exibe valores em R$.
var cultura = new CultureInfo("pt-BR");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(cultura),
    SupportedCultures = new List<CultureInfo> { cultura },
    SupportedUICultures = new List<CultureInfo> { cultura }
});

app.UseStaticFiles();
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Vinhos}/{action=Index}/{id?}");

app.Run();
