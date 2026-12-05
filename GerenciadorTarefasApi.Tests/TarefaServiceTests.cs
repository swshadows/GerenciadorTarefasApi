using GerenciadorTarefasApi.Data;
using GerenciadorTarefasApi.DTOs;
using GerenciadorTarefasApi.Models;
using GerenciadorTarefasApi.Services;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace GerenciadorTarefasApi.Tests
{
    public class TarefaServiceTests : IDisposable
    {

        private readonly SqliteConnection _connection;
        private readonly AppDbContext _context;
        private readonly TarefaService _service;

        public TarefaServiceTests()
        {
            _connection = new SqliteConnection("DataSource=:memory:");
            _connection.Open();

            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            _context = new AppDbContext(options);
            _context.Database.EnsureCreated();

            _service = new TarefaService(_context);
        }


        [Fact]
        public async Task CriarAsync_DeveCriarTarefaComStatusPendente()
        {
            var dto = new CriarTarefaDto
            {
                Titulo = "Test title",
                Descricao = "Teste description"
            };
            var resultado = await _service.CriarAsync(dto);
            Assert.NotNull(resultado);
            Assert.True(resultado.Id > 0);
            Assert.Equal(dto.Titulo, resultado.Titulo);
            Assert.Equal(StatusTarefa.Pendente, resultado.Status);
        }

        [Fact]
        public async Task AtualizarStatusAsync_DeveAlterarStatusQuandoTarefaExiste()
        {
            var criada = await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task 1" });
            var atualizada = await _service.AtualizarStatusAsync(criada.Id, StatusTarefa.Concluida);

            Assert.NotNull(atualizada);
            Assert.Equal(StatusTarefa.Concluida, atualizada.Status);
        }

        [Fact]
        public async Task AtualizarStatusAsync_DeveRetornarNullQuandoTarefaNaoExiste()
        {
            var resultado = await _service.AtualizarStatusAsync(999, StatusTarefa.Concluida);

            Assert.Null(resultado);
        }

        [Fact]
        public async Task ExcluirAsync_DeveRemoverTarefaERetornarTrue()
        {
            var criada = await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task to exclude" });

            var excluiu = await _service.ExcluirAsync(criada.Id);
            var buscaAposExcluir = await _service.BuscarPorIdAsync(criada.Id);

            Assert.True(excluiu);
            Assert.Null(buscaAposExcluir);
        }

        [Fact]
        public async Task ListarTodasAsync_DeveRetornarTodasAsTarefasCadastradas()
        {
            await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task 1" });
            await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task 2" });

            var lista = await _service.ListarTodasAsync(null, 1, 10);

            Assert.Equal(2, lista.Count());
        }

        [Fact]
        public async Task ListarTodasAsync_DeveFiltrarPorStatus_QuandoStatusInformado()
        {
            await _service.CriarAsync(new CriarTarefaDto { Titulo = "Pending task" });
            var t2 = await _service.CriarAsync(new CriarTarefaDto { Titulo = "Done task" });
            await _service.AtualizarStatusAsync(t2.Id, StatusTarefa.Concluida);

            var resultado = await _service.ListarTodasAsync(StatusTarefa.Concluida, 1, 10);

            Assert.Single(resultado);
            Assert.Equal("Done task", resultado.First().Titulo);
        }

        [Fact]
        public async Task ListarTodasAsync_DevePaginarResultadosCorretamente()
        {
            await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task 1" });
            await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task 2" });
            await _service.CriarAsync(new CriarTarefaDto { Titulo = "Task 3" });

            var pagina2 = await _service.ListarTodasAsync(null, 2, 2);

            Assert.Single(pagina2);
            Assert.Equal("Task 3", pagina2.First().Titulo);
        }

        [Fact]
        public async Task BuscarPorIdAsync_DeveRetornarTarefa_QuandoIdExiste()
        {
            var criada = await _service.CriarAsync(new CriarTarefaDto { Titulo = "Some task" });
            var encontrada = await _service.BuscarPorIdAsync(criada.Id);

            Assert.NotNull(encontrada);
            Assert.Equal(criada.Id, encontrada.Id);
            Assert.Equal(criada.Titulo, encontrada.Titulo);
        }

        [Fact]
        public async Task AtualizarAsync_DeveEditarTituloDescricaoEStatus()
        {
            var criada = await _service.CriarAsync(new CriarTarefaDto
            {
                Titulo = "Old title",
                Descricao = "Old description"
            });

            var dtoAtualizacao = new AtualizarTarefaDto
            {
                Titulo = "New title",
                Descricao = "New description",
                Status = StatusTarefa.EmAndamento
            };

            var atualizada = await _service.AtualizarAsync(criada.Id, dtoAtualizacao);

            Assert.NotNull(atualizada);
            Assert.Equal("New title", atualizada.Titulo);
            Assert.Equal("New description", atualizada.Descricao);
            Assert.Equal(StatusTarefa.EmAndamento, atualizada.Status);
        }

        public void Dispose()
        {
            _context.Dispose();
            _connection.Dispose();
        }
    }
}
