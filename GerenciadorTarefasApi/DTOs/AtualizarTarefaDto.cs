using GerenciadorTarefasApi.Models;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.DTOs
{
    public class AtualizarTarefaDto
    {
        [Required(ErrorMessage = "O título é obrigatório")]
        [MaxLength(100, ErrorMessage = "O titulo deve ter no máximo 100 caracteres")]
        public string Titulo { get; set; } = string.Empty;

        [MaxLength(500, ErrorMessage = "A descrição deve ter no máximo 500 caracteres")]
        public string? Descricao { get; set; }

        [Required(ErrorMessage = "O status é obrigatório")]
        [EnumDataType(typeof(StatusTarefa), ErrorMessage = "Status inválido. Use: 0 (Pendente), 1 (EmAndamento) ou 2 (Concluida).")]
        public StatusTarefa Status { get; set; }
    }
}
