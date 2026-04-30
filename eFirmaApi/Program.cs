using eFirmaApi;
using eFirmaApi.Common;
using eFirmaApi.Context;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Reflection;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
var key = "¡SekurityPjo@KeyJWT!superSecreta...";
// Add services to the container.
ConfigurationManager configuration = builder.Configuration; // allows both to access and to set up the config
IWebHostEnvironment environment = builder.Environment;
AppSettings.Instance.SetConfiguration(configuration);


builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Leer lista de orígenes desde appsettings.json
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>();


builder.Services.AddCors(options =>
        options.AddPolicy("PolicyPJEO", policy =>
        {
            policy
            .WithOrigins(allowedOrigins)
            .AllowAnyMethod()
            .AllowAnyHeader();

        }));


var myCONN = builder.Configuration.GetConnectionString("SQlConnection").ToString();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDbContextPool<DBContextNotificacionAPI>(options => options.UseSqlServer(myCONN, providerOptions => providerOptions.EnableRetryOnFailure()));
builder.Services.AddScoped<IhttpClientService, httpClientService>();

// Leer lista de orígenes desde appsettings.json
var authority = builder.Configuration.GetSection("authority:issuer").Get<string>();
//audience
var audience = builder.Configuration.GetSection("authority:audience").Get<string>();

//CONFIGURAMOS LA AUTENTICACION CON JWT
//CONFIGURAMOS LA AUTENTICACION CON JWT aplicando JWKS(llaves publicas) por defecto
builder.Services.AddAuthentication(options =>
{
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;

}).AddJwtBearer(options =>
{
    options.Authority = authority; // tu servidor de identidad
    options.Audience = audience;
    options.RequireHttpsMetadata = false;
    //options.SaveToken = true;
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidIssuer = authority,
        ValidateAudience = true,
        ValidAudience = audience,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,
        RequireExpirationTime = true,

        ClockSkew = TimeSpan.Zero

    };
});

builder.Services.AddAuthorization();
builder.Services.AddControllers();
//FIN DE CONFIGURACION JWT

//Para pedir autorizacion ApiKey en UI swager
builder.Services.AddSwaggerGen(option =>
{
    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    option.IncludeXmlComments(xmlPath);

    option.SwaggerDoc("v1", new OpenApiInfo { Title = "Firma Electrónica Avanzada (FIREL)", Version = "v1" });

    //JWT
    option.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        Description = "Input your JWT token in this format: Bearer {your token}",
    });
    option.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            new string[] { }
        }
    });
});
//fin

var app = builder.Build();

// Configure the HTTP request pipeline.
//if (app.Environment.IsDevelopment())
//{
    app.UseSwagger();
    app.UseSwaggerUI();
//}
app.UseCors("PolicyPJEO");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
