using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using Safion.API;
using Safion.BL;
using Safion.DAL;
using Safion.DAL.Context;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);


var _corsAllowAny = "allowAnyPolicy";

builder.Services.AddCors(options =>
{
    options.AddPolicy(_corsAllowAny, policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Safion API",
        Version = "v1"
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        In = ParameterLocation.Header,
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        Description = "Paste only JWT token"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });

    var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);

    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

builder.Services.AddRepositories();
builder.Services.AddAutoMapper(cfg => { }, typeof(Program).Assembly);
builder.Services.AddServices();
builder.Services.AddFluentValidation();

builder.Services.AddJwt(builder.Configuration);
builder.Services.AddAuthorization();

builder.Services.AddDbContext<SafionDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("MsSql"),
        sqlOptions =>
        {
            sqlOptions.EnableRetryOnFailure();
        }));

var app = builder.Build();

//app.UseMiddleware<ExceptionMiddleware>();

//if (app.Environment.IsDevelopment())
//{
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.ConfigObject.AdditionalItems.Add("persistAuthorization", "true");
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Safion-group API v1");
    c.DocExpansion(Swashbuckle.AspNetCore.SwaggerUI.DocExpansion.None);
    c.DisplayRequestDuration();
});
//}
app.UseStaticFiles();
app.UseHttpsRedirection();

app.UseCors(_corsAllowAny);

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
