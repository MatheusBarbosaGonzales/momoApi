using momoApi.Dto;
using momoApi.Service;

namespace momoApi.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/user").WithTags("users");

        group.MapPost("", async (CreateUserByAdminDto dto, IUserService userService) =>
        {
            var user = await userService.CreateUserAdmin(dto);
            return Results.Created(string.Empty, user);
        }).RequireAuthorization(policy => policy.RequireRole("ADMIN"));

        group.MapGet("", async (IUserService userService) => Results.Ok( await userService.GetAll())).RequireAuthorization(policy => policy.RequireRole("ADMIN"));
    }
}