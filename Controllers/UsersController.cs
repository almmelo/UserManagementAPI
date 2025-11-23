using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static int _nextId = 1;

    // ✅ Tornar a lista acessível ao middleware
    internal static readonly List<User> Users = new();

    [HttpGet]
    public IActionResult GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
    {
        try
        {
            var pagedUsers = Users
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return Ok(pagedUsers);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno ao listar usuários: {ex.Message}");
        }
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        try
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            return user == null ? NotFound("Usuário não encontrado.") : Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno ao buscar usuário: {ex.Message}");
        }
    }

    [HttpPost]
    public IActionResult Create(User user)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            // ✅ Middleware de RegrasNegociosMiddleware cuida da validação de e-mail duplicado
            user.Id = _nextId++;
            Users.Add(user);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno ao criar usuário: {ex.Message}");
        }
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, User updatedUser)
    {
        try
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("Usuário não encontrado.");

            // ✅ Middleware pode ser expandido futuramente para validar regras também em PUT
            user.Name = updatedUser.Name;
            user.Email = updatedUser.Email;
            return Ok(user);
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno ao atualizar usuário: {ex.Message}");
        }
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        try
        {
            var user = Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound("Usuário não encontrado.");

            Users.Remove(user);
            return NoContent();
        }
        catch (Exception ex)
        {
            return StatusCode(500, $"Erro interno ao remover usuário: {ex.Message}");
        }
    }
}

public class User
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nome é obrigatório.")]
    [MinLength(3, ErrorMessage = "Nome deve ter pelo menos 3 caracteres.")]
    public string Name { get; set; } = "";

    [Required(ErrorMessage = "Email é obrigatório.")]
    [EmailAddress(ErrorMessage = "Formato de email inválido.")]
    public string Email { get; set; } = "";
}
