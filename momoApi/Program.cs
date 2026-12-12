using System.Security.Claims;
using System.Text;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using momoApi.Data;
using momoApi.Dto;
using momoApi.Endpoints;
using momoApi.Model;
using momoApi.Repository;
using momoApi.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

#region Banco de dados
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<DatabaseContext>(options => options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));
#endregion

#region Repositories

builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IBankAccountRepository, BankAccountRepository>();
builder.Services.AddScoped<ITransactionRepository, TransactionRepository>();

#endregion

#region Services

builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();
builder.Services.AddScoped<IUserService, UserService>();

#endregion

#region AutoMapper

builder.Services.AddAutoMapper(c =>
{
    c.AllowNullCollections = true;
    c.AllowNullDestinationValues = true;

    c.CreateMap<CreateUserDto, UserModel>();
    c.CreateMap<CreateUserByAdminDto, UserViewDto>();
    c.CreateMap<UserModel, UserViewDto>();

});


#endregion

#region Json Configuration

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(
        new JsonStringEnumConverter(allowIntegerValues: false));
});

#endregion

#region JWT Token
var jwtSecret = Encoding.ASCII.GetBytes("Colocar variavel do user secrets");
var signingKey = new SymmetricSecurityKey(jwtSecret);

builder.Services.AddSingleton<TokenService>();


builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            
            ValidateIssuer = false,
            ValidIssuer = "MomoApi",
            
            ValidateAudience = true,
            ValidAudience = "MomoApi",

            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,

            RequireSignedTokens = true,
            RequireExpirationTime = true,
            
            ValidAlgorithms = new[]
            {
                SecurityAlgorithms.HmacSha256
            },

            NameClaimType = ClaimTypes.Name,
            RoleClaimType = ClaimTypes.Role
            
        };
    });

builder.Services.AddAuthorization();

#endregion

#region Validation

builder.Services.AddValidation();

#endregion

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider
        .GetRequiredService<DatabaseContext>();

    await context.Database.MigrateAsync();
}

app.MapAuthEndpoints();
app.MapUserEndpoints();

app.Run();