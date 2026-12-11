using momoApi.Dto;
using momoApi.Service;

namespace momoApi.Endpoints;

public static class UserEndpoints
{
    public static void MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/user").WithTags("users");

        group.MapPost("", async (CreateUserDto dto, IUserService userService) =>
        {
            await userService.CreateUser(dto);           
            return Results.Created();
        }).RequireAuthorization();
    }
}