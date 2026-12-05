using GerenciadorTarefasApi.DTOs;
using GerenciadorTarefasApi.Models;
using GerenciadorTarefasApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace GerenciadorTarefasApi.Controllers
{
    [ApiController]
    [Route("/api/[controller]")]
    public class TarefasController : ControllerBase
    {
        private readonly ITarefaService _tarefaService;
        public TarefasController(ITarefaService tarefaService)
        {
            _tarefaService = tarefaService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Tarefa>>> ListarTodas(
            [FromQuery] StatusTarefa? status,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10
            )
        {
            var tarefas = await _tarefaService.ListarTodasAsync(status, page, pageSize);
            return Ok(tarefas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tarefa>> BuscarPorId(int id)
        {
            var tarefa = await _tarefaService.BuscarPorIdAsync(id);
            if (tarefa == null)
                return NotFound(new { mensagem = "Tarefa não encontrada." });

            return Ok(tarefa);
        }

        [HttpPost]
        public async Task<ActionResult<Tarefa>> Criar([FromBody] CriarTarefaDto dto)
        {
            var novaTarefa = await _tarefaService.CriarAsync(dto);
            return CreatedAtAction(nameof(BuscarPorId), new { id = novaTarefa.Id }, novaTarefa);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Tarefa>> Atualizar(int id, [FromBody] AtualizarTarefaDto dto)
        {
            var tarefaAtualizada = await _tarefaService.AtualizarAsync(id, dto);
            if (tarefaAtualizada == null)
                return NotFound(new { mensagem = "Tarefa não encontrada." });

            return Ok(tarefaAtualizada);
        }

        [HttpPatch("{id}/status")]
        public async Task<ActionResult<Tarefa>> AtualizarStatus(int id, [FromBody] AtualizarStatusDto dto)
        {
            var tarefaAtualizada = await _tarefaService.AtualizarStatusAsync(id, dto.Status);
            if (tarefaAtualizada == null)
                return NotFound(new { mensagem = "Tarefa não encontrada." });

            return Ok(tarefaAtualizada);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Excluir(int id)
        {
            var excluida = await _tarefaService.ExcluirAsync(id);
            if (!excluida)
                return NotFound(new { mensagem = "Tarefa não encontrada." });

            return NoContent();
        }

    }
}
