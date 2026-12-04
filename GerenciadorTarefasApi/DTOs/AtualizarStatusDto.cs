using GerenciadorTarefasApi.Models;
using System.ComponentModel.DataAnnotations;

namespace GerenciadorTarefasApi.DTOs
{
    public class AtualizarStatusDto
    {
        [Required(ErrorMessage = "O novo status é obrigatório")]
        public StatusTarefa Status { get; set; }
    }
}
