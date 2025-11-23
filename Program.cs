using UserManagementAPI.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços necessários
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configuração do pipeline de middleware

// 1️⃣ Middleware de tratamento de erros primeiro
app.UseMiddleware<ErrorHandlingMiddleware>();

// 2️⃣ Middleware de autenticação em seguida
app.UseMiddleware<TokenAuthenticationMiddleware>();

// 3️⃣ Middleware de regras de negócio (valida duplicidade de e-mail, etc.)
app.UseMiddleware<RegrasNegociosMiddleware>();

// 4️⃣ Middleware de logging por último
app.UseMiddleware<LoggingMiddleware>();

// Swagger e Controllers
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();

app.Run();