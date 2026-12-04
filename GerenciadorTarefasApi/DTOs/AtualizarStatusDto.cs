using GerenciadorTarefasApi.Models;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.DTOs
{
    public class AtualizarStatusDto
    {
        [Required(ErrorMessage = "O novo status é obrigatório")]
        [EnumDataType(typeof(StatusTarefa), ErrorMessage = "Status inválido. Use: 0 (Pendente), 1 (EmAndamento) ou 2 (Concluida).")]
        public StatusTarefa Status { get; set; }
    }
}
