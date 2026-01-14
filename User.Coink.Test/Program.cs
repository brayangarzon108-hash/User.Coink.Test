using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using NLog;
using NLog.Web;
using System.Text;
using TCI.API.DataAccess.DataAccess.CRUD.Procesos.NroSolicitudDato;


var logger = NLog.LogManager.Setup().LoadConfigurationFromFile().GetCurrentClassLogger();
logger.Error("Inicio la ejecución");

try
{

    // Add services to the container.
    var builder = WebApplication.CreateBuilder(args);

    builder.Services.AddControllers();

    // Logger File
    builder.Logging.ClearProviders();
    builder.Host.UseNLog();

    //var connectionString = builder.Configuration.GetConnectionString("sstDb");
    //builder.Services.AddDbContext<SSTDbContext>(options => options.UseSqlServer(connectionString));

    #region Add Transient 
    // Management User and Rol
    builder.Services.AddTransient<IUserRepository, UserRepository>();
    builder.Services.AddTransient<IUserCore, UserCore>();
    #endregion

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen();

    // Add CORS support
    builder.Services.AddCors(options =>
    {
        options.AddPolicy("MyAllowAllHeadersPolicy", policy =>
        {
            policy.WithOrigins("*")
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
    });

    builder.Services.AddControllers();


    //Auth
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
    {

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(builder.Configuration["JWT:Key"]))
        };
    });

    // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
    builder.Services.AddSwaggerGen(c =>
    {
        //c.EnableAnnotations();
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Services",
            Version = "v.1.0.10",
            Description = "Web Api",
            TermsOfService = new Uri("https://www.youtube.com/?app=desktop&hl=es"),
            Contact = new OpenApiContact
            {
                Name = "Contáctanos - Website",
                Url = new Uri("https://www.youtube.com/?app=desktop&hl=es")
            },
            License = new OpenApiLicense
            {
                Name = "Licencia",
                Url = new Uri("https://www.youtube.com/?app=desktop&hl=es")
            }
        });
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            In = ParameterLocation.Header,
            Description = "Please enter a valid token",
            Name = "Authorization",
            Type = SecuritySchemeType.Http,
            BearerFormat = "JWT",
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(document => new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("bearer", document)] = []
        });
    });

    var services = builder.Services;

    var app = builder.Build();

    app.UseCors("MyAllowAllHeadersPolicy");

    app.Use(async (context, next) =>
    {
        context.Response.Headers.Add("X-Frame-Options", "DENY");
        context.Response.Headers.Add("Content-Security-Policy", "frame-ancestors 'none'");
        await next();
    });

    // Configure the HTTP request pipeline.
    if (app.Environment.IsDevelopment())
    {
        app.UseSwagger();
        app.UseSwaggerUI();
    }

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.MapControllers();

    app.Run();
}
catch (Exception e)
{
    logger.Error(e, "Error [500] Internal Server Error: Se detuvo el sistema por el siguiente error inesperado: " + e.Message);
    throw;
}
finally
{
    NLog.LogManager.Shutdown();
}