using GerenciadorTarefasApi.Data;
using GerenciadorTarefasApi.DTOs;
using GerenciadorTarefasApi.Models;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Services
{
    public class TarefaService : ITarefaService
    {
        private readonly AppDbContext _context;
        public TarefaService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Tarefa>> ListarTodasAsync(StatusTarefa? status, int page = 1, int pageSize = 10)
        {
            var query = _context.Tarefas.AsQueryable();
            if (status.HasValue)
            {
                query = query.Where(t => t.Status == status.Value);
            }


            return await query.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        }

        public async Task<Tarefa?> BuscarPorIdAsync(int id)
        {
            return await _context.Tarefas.FindAsync(id);
        }

        public async Task<Tarefa> CriarAsync(CriarTarefaDto dto)
        {
            var novaTarefa = new Tarefa
            {
                Titulo = dto.Titulo,
                Descricao = dto.Descricao,
                DataCriacao = DateTime.UtcNow,
                Status = StatusTarefa.Pendente
            };

            _context.Tarefas.Add(novaTarefa);
            await _context.SaveChangesAsync();
            return novaTarefa;
        }

        public async Task<Tarefa?> AtualizarAsync(int id, AtualizarTarefaDto dto)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null) return null;

            tarefa.Titulo = dto.Titulo;
            tarefa.Descricao = dto.Descricao;
            tarefa.Status = dto.Status;

            await _context.SaveChangesAsync();
            return tarefa;
        }

        public async Task<Tarefa?> AtualizarStatusAsync(int id, StatusTarefa novoStatus)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null) return null;

            tarefa.Status = novoStatus;

            await _context.SaveChangesAsync();
            return tarefa;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var tarefa = await _context.Tarefas.FindAsync(id);
            if (tarefa == null) return false;

            _context.Tarefas.Remove(tarefa);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
