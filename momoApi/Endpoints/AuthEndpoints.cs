using momoApi.Dto;
using momoApi.Repository;
using momoApi.Service;

namespace momoApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("auth");

        group.MapPost("/login", async (LoginDto dto, IAuthService authService) =>
        {
            var token = await authService.Authenticate(dto.Email, dto.Password);
            return Results.Ok(new {Token = token});
        }).AllowAnonymous();

        group.MapPost("/register", async (CreateUserDto dto, IUserService userService) =>
        {
            var userView = await userService.CreateUser(dto);
            return Results.Created(string.Empty, userView);
        }).AllowAnonymous();

    }
}