using Consona.Infrastructure.Identity;
using Consona.Infrastructure.Persistence;
using Consona.Api.ExceptionHandling;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Consona.Application.Persons.Repositories;
using Consona.Infrastructure.Persistence.Repositories;
using Consona.Application.Persons.UseCases.CreatePerson;
using Consona.Application.Persons.UseCases.GetPerson;
using Consona.Application.Abstractions.Persistence;
using Consona.Application.Instruments.UseCases.GetInstrument;
using Consona.Application.Instruments.UseCases.CreateInstrument;
using Consona.Application.Instruments.Repositories;
using Consona.Application.Naipes.UseCases.CreateNaipe;
using Consona.Application.Naipes.UseCases.GetNaipe;
using Consona.Application.Naipes.Repositories;
using Consona.Application.Members.Repositories;
using Consona.Application.Members.UseCase.GetMember;
using Consona.Application.Members.UseCase.CreateMember;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Controllers da API
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// Entity Framework
builder.Services.AddDbContext<ConsonaDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("ConexãoPadrao"));
});

// Injeção de Dependência para repositórios e serviços
builder.Services.AddScoped<IPersonRepository, PersonRepository>();
builder.Services.AddScoped<IInstrumentRepository, InstrumentRepository>();
builder.Services.AddScoped<INaipeRepository, NaipeRepository>();
builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<IUnitOfWork>(serviceProvider =>
    serviceProvider.GetRequiredService<ConsonaDbContext>());
builder.Services.AddScoped<CreatePersonServices>();
builder.Services.AddScoped<GetPersonServices>();
builder.Services.AddScoped<GetInstrumentServices>();
builder.Services.AddScoped<CreateInstrumentServices>();
builder.Services.AddScoped<CreateNaipesServices>();
builder.Services.AddScoped<GetNaipesServices>();
builder.Services.AddScoped<CreateMemberServices>();
builder.Services.AddScoped<GetMembersServices>();

// Identity
builder.Services
    .AddIdentityCore<ApplicationUser>()
    .AddRoles<IdentityRole<Guid>>()
    .AddEntityFrameworkStores<ConsonaDbContext>()
    .AddDefaultTokenProviders();

// Autenticação e autorização
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Gerador OpenAPI nativo do ASP.NET Core
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    // Documento OpenAPI:
    // /openapi/v1.json
    app.MapOpenApi();

    // Interface Swagger:
    // /swagger
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint(
            "/openapi/v1.json",
            "Consona API v1");

        options.RoutePrefix = "swagger";
        options.DocumentTitle = "Consona API";
    });
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();


app.Run();
