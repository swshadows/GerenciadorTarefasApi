using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.Models
{
    public class Tarefa
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "O título é obrigatório")]
        [MaxLength(100, ErrorMessage = "O título deve ter no máximo 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;
        [MaxLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string? Descricao { get; set; }
        public DateTime DataCriacao { get; set; } = DateTime.UtcNow;
        public StatusTarefa Status { get; set; } = StatusTarefa.Pendente;
    }
}
