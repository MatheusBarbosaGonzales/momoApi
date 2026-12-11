using momoApi.Dto;
using momoApi.Service;

namespace momoApi.Endpoints;

public static class AuthEndpoints
{
    public static void MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/auth").WithTags("auth");

        group.MapPost("login", async (LoginDto dto, IAuthService authService) =>
        {
            var token = await authService.Authenticate(dto.Email, dto.Password);
            return Results.Ok(new {Token = token});
        }).AllowAnonymous();
    }
}