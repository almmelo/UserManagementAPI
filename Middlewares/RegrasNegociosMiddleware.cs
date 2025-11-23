using System.Text.Json;
using UserManagementAPI.Controllers;

namespace UserManagementAPI.Middlewares;

public class RegrasNegociosMiddleware
{
    private readonly RequestDelegate _next;

    public RegrasNegociosMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Intercepta apenas requisições de criação de usuário
        if (context.Request.Path.StartsWithSegments("/api/users") &&
            context.Request.Method.Equals("POST", StringComparison.OrdinalIgnoreCase))
        {
            context.Request.EnableBuffering();
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            var user = JsonSerializer.Deserialize<User>(body, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (user != null)
            {
                var exists = UsersController.Users.Any(u =>
                    u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase));

                if (exists)
                {
                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                    await context.Response.WriteAsJsonAsync(new { error = "E-mail já cadastrado." });
                    return; // não prossegue no pipeline
                }
            }
        }

        // Continua o pipeline normalmente
        await _next(context);
    }
}
