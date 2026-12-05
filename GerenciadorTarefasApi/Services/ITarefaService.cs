using GerenciadorTarefasApi.DTOs;
using GerenciadorTarefasApi.Models;

namespace GerenciadorTarefasApi.Services
{
    public interface ITarefaService
    {
        Task<IEnumerable<Tarefa>> ListarTodasAsync(StatusTarefa? status, int page = 1, int pageSize = 10);
        Task<Tarefa?> BuscarPorIdAsync(int id);
        Task<Tarefa> CriarAsync(CriarTarefaDto dto);
        Task<Tarefa?> AtualizarAsync(int id, AtualizarTarefaDto dto);
        Task<Tarefa?> AtualizarStatusAsync(int id, StatusTarefa novoStatus);
        Task<bool> ExcluirAsync(int id);

    }
}
