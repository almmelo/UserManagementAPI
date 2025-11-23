using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace UserManagementAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private static int _nextId = 1;
        private static readonly List<User> users = new();

        [HttpGet]
        public IActionResult GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            try
            {
                var pagedUsers = users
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
                var user = users.FirstOrDefault(u => u.Id == id);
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

                user.Id = _nextId++;
                users.Add(user);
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

                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound("Usuário não encontrado.");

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
                var user = users.FirstOrDefault(u => u.Id == id);
                if (user == null) return NotFound("Usuário não encontrado.");

                users.Remove(user);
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
}