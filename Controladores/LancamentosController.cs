using Microsoft.AspNetCore.Mvc;
using CalculadoraGastos.Models;
using CalculadoraGastos.Services;

namespace CalculadoraGastos.Controllers;

[ApiController]
[Route("api/lancamentos")]
public class LancamentosController : ControllerBase
{
    private readonly Gerenciador _gerenciador;

    public LancamentosController(Gerenciador gerenciador)
    {
        _gerenciador = gerenciador;
    }

    // GET: /api/lancamentos
    [HttpGet]
    public ActionResult<List<Despesa>> ObterLancamentos()
    {
        return Ok(_gerenciador.ObterTodas());
    }

    // POST: /api/lancamentos
    [HttpPost]
    public ActionResult<Despesa> Adicionar([FromBody] Despesa despesa)
    {
        if (string.IsNullOrWhiteSpace(despesa.Descricao))
        {
            return BadRequest("A descrição é obrigatória.");
        }

        if (despesa.Valor <= 0)
        {
            return BadRequest("O valor deve ser maior que zero.");
        }

        if (string.IsNullOrWhiteSpace(despesa.Categoria))
        {
            return BadRequest("A categoria é obrigatória.");
        }

        despesa.Id = ProximoId();

        _gerenciador.Add(despesa);

        return Ok(despesa);
    }

    // DELETE: /api/lancamentos/1
    [HttpDelete("{id}")]
    public IActionResult Remover(int id)
    {
        var removido = _gerenciador.Remover(id);

        if (!removido)
        {
            return NotFound("Lançamento não encontrado.");
        }

        return NoContent();
    }

    // GET: /api/lancamentos/resumo
    [HttpGet("resumo")]
    public IActionResult Resumo()
    {
        var entradas = _gerenciador.Entradas();
        var saidas = _gerenciador.Saidas();
        var saldo = _gerenciador.ObterSaldo();

        return Ok(new
        {
            income = entradas,
            expense = saidas,
            balance = saldo
        });
    }

    // GET: /api/lancamentos/categorias
    [HttpGet("categorias")]
    public IActionResult Categorias()
    {
        return Ok(_gerenciador.GastosPorCategoria());
    }

    // GET: /api/lancamentos/diagnostico
    [HttpGet("diagnostico")]
    public IActionResult Diagnostico()
    {
        return Ok(new
        {
            message = _gerenciador.Diagnosticar()
        });
    }

    // DELETE: /api/lancamentos
    [HttpDelete]
    public IActionResult Limpar()
    {
        _gerenciador.Limpar();

        return NoContent();
    }

    private int ProximoId()
    {
        var lancamentos = _gerenciador.ObterTodas();

        if (lancamentos.Count == 0)
        {
            return 1;
        }

        return lancamentos.Max(d => d.Id) + 1;
    }
}