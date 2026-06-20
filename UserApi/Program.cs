using UserApi.Middleware;
using UserApi.Models;
using UserApi.Services;
using UserApi.Validation;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IUserService, UserService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<RequestLoggingMiddleware>();
app.UseMiddleware<ApiKeyMiddleware>();

app.MapGet("/health", () => Results.Ok(new { status = "healthy" }))
    .WithName("HealthCheck")
    .WithOpenApi();

app.MapGet("/api/users", (IUserService userService) => Results.Ok(userService.GetAll()))
    .WithName("GetUsers")
    .WithOpenApi();

app.MapGet("/api/users/{id:int}", (int id, IUserService userService) =>
{
    var user = userService.GetById(id);
    return user is null ? Results.NotFound(new { error = $"User with id {id} was not found." }) : Results.Ok(user);
})
.WithName("GetUserById")
.WithOpenApi();

app.MapPost("/api/users", (CreateUserRequest request, IUserService userService) =>
{
    var validationResult = ValidationHelper.Validate(request);
    if (validationResult is not null)
    {
        return validationResult;
    }

    if (userService.EmailExists(request.Email))
    {
        return Results.Conflict(new { error = "A user with this email already exists." });
    }

    var user = userService.Create(request);
    return Results.Created($"/api/users/{user.Id}", user);
})
.WithName("CreateUser")
.WithOpenApi();

app.MapPut("/api/users/{id:int}", (int id, UpdateUserRequest request, IUserService userService) =>
{
    var validationResult = ValidationHelper.Validate(request);
    if (validationResult is not null)
    {
        return validationResult;
    }

    if (userService.EmailExists(request.Email, excludeUserId: id))
    {
        return Results.Conflict(new { error = "A user with this email already exists." });
    }

    var user = userService.Update(id, request);
    return user is null ? Results.NotFound(new { error = $"User with id {id} was not found." }) : Results.Ok(user);
})
.WithName("UpdateUser")
.WithOpenApi();

app.MapDelete("/api/users/{id:int}", (int id, IUserService userService) =>
{
    var deleted = userService.Delete(id);
    return deleted ? Results.NoContent() : Results.NotFound(new { error = $"User with id {id} was not found." });
})
.WithName("DeleteUser")
.WithOpenApi();

app.Run();
