
using System.Text;
using CollegeAttendance.Api.Application.Mapping;
using CollegeAttendance.Api.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// 1. Database Connection
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("CollegeAttendanceDb")));

// 2. AutoMapper
builder.Services.AddAutoMapper(cfg =>
    cfg.AddProfile<MappingProfile>());

// 3. JWT Authentication
var jwt = builder.Configuration.GetSection("Jwt");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = jwt["Issuer"],
            ValidAudience = jwt["Audience"],

            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(jwt["Key"]!)),

            ClockSkew = TimeSpan.Zero
        };
    });

// 4. Authorization
builder.Services.AddAuthorization();

// 5. CORS for Angular
builder.Services.AddCors(options =>
{
    options.AddPolicy("Angular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// 6. Controllers
builder.Services.AddControllers();

// 7. Swagger Services
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(c =>
{
    // Bearer Token Definition
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste only the JWT token"
    });

    // Bearer Token Requirement
    c.AddSecurityRequirement(document =>
        new OpenApiSecurityRequirement
        {
            [new OpenApiSecuritySchemeReference("Bearer", document)] =
                new List<string>()
        });
});

// 8. Build Application
var app = builder.Build();

// 9. Swagger Middleware
app.UseSwagger();
app.UseSwaggerUI();

// 10. HTTPS
app.UseHttpsRedirection();

// 11. CORS
app.UseCors("Angular");

// 12. Authentication
app.UseAuthentication();

// 13. Authorization
app.UseAuthorization();

// 14. Map Controllers
app.MapControllers();

// 15. Run Application
app.Run();
