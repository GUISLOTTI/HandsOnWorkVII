using HandsOnWorkVII.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HandsOnWorkVII.Controllers
{
    public class ControllerAnalitico : ControllerBase
    {
        private readonly AppDbContext _context;
        public ControllerAnalitico(AppDbContext context) => _context = context;


        [HttpGet("Pagamentos-Por-Propriedade")]
        public async Task<IActionResult> PagamentosPorPropriedade()
        {
            var pagamentos = await _context.Pagamentos
            .Include(p => p.Imovel)
            .ThenInclude(i => i.TipoImovel)
            .AsNoTracking()
            .ToListAsync();

            var resultado = pagamentos
                .Where(p => p.Imovel != null)
                .GroupBy(p => p.Imovel.Id)
                .Select(g => new
                {
                    ImovelId = g.Key,
                    ImovelDescricao = g.First().Imovel?.Descricao ?? string.Empty,
                    Total = g.Sum(x => x.ValorPagamento)
                })
                .OrderByDescending(x => x.Total)
                .ToList();

            return Ok(resultado);
        }

        [HttpGet("Vendas-Por-Mes")]
        public async Task<IActionResult> VendasPorMes()
        {
            var pagamentos = await _context.Pagamentos
                .Include(p => p.Imovel)
                .AsNoTracking()
                .ToListAsync();

            var resultado = pagamentos
                .Where(p => p.DataPagamento != DateTime.MinValue)
                .GroupBy(p => new { p.DataPagamento.Year, p.DataPagamento.Month })
                .Select(g => new
                {
                    MonthYear = $"{g.Key.Month:00}/{g.Key.Year}",
                    Total = g.Sum(x => x.ValorPagamento)
                })
                .OrderBy(x => x.MonthYear)
                .ToList();

            return Ok(resultado);
        }

        [HttpGet("Vendas-Por-Tipo")]
        public async Task<IActionResult> VendasPorTipo()
        {
            var pagamentos = await _context.Pagamentos
                .Include(p => p.Imovel)
                    .ThenInclude(i => i.TipoImovel)
                .AsNoTracking()
                .ToListAsync();

            var totalCount = pagamentos.Count;
            if (totalCount == 0) return Ok(new object[0]);

            var resultado = pagamentos
                .GroupBy(p => p.Imovel?.TipoImovel?.Tipo ?? "Sem Tipo")
                .Select(g => new
                {
                    TipoImovel = g.Key,
                    Quantidade = g.Count(),
                    Percentual = Math.Round((decimal)g.Count() * 100m / totalCount, 2)
                })
                .OrderByDescending(x => x.Percentual)
                .ToList();

            return Ok(resultado);
        }
    }
}