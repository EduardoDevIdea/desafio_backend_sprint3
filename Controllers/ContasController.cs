using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.DTOs;
using desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace desafio_backend_sprint3_Eduardo_Gomes_de_Santana.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ContasController : ControllerBase
    {
        private readonly IContaService _service;

        public ContasController(IContaService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var contas = await _service.GetAllAsync();
            return Ok(contas);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var conta = await _service.GetByIdAsync(id);
            if (conta == null)
                return NotFound(new { mensagem = "Conta não encontrada." });
            return Ok(conta);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ContaCreateDto dto)
        {
            try
            {
                var conta = await _service.CreateAsync(dto);
                // 201 Created + Location: /api/contas/{id}
                return CreatedAtAction(nameof(GetById), new { id = conta.Id }, conta);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Update(int id, [FromBody] ContaUpdateDto dto)
        {
            var conta = await _service.UpdateAsync(id, dto);
            if (conta == null)
                return NotFound(new { mensagem = "Conta não encontrada." });
            return Ok(conta);
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "AdminOnly")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted)
                return NotFound(new { mensagem = "Conta não encontrada." });
            return NoContent(); // 204
        }

        [HttpPost("{id}/saque")]
        public async Task<IActionResult> Sacar(int id, [FromBody] SaqueDto dto)
        {
            try
            {
                var saldo = await _service.RealizarSaqueAsync(id, dto.Valor);
                return Ok(new { mensagem = "Saque realizado com sucesso.", saldo });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { mensagem = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { mensagem = ex.Message });
            }
        }
    }
}