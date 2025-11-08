using EstoqueAPI.Features.Produtos.AdicionarProduto;
using EstoqueAPI.Features.Produtos.AtualizarProduto;
using EstoqueAPI.Features.Produtos.ConsultarProduto;
using EstoqueAPI.Features.Produtos.ListarProdutos;
using EstoqueAPI.Features.Produtos.MovimentarEstoque;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace EstoqueAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IMediator _mediator;

    public ProdutosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Adicionar(AdicionarProdutoCommand command)
    {
        var result = await _mediator.Send(command);

        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return CreatedAtAction(nameof(ConsultarPorId), new { id = result.Data }, result.Data);
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] bool? apenasAtivos = true)
    {
        var result = await _mediator.Send(new ListarProdutosQuery(apenasAtivos));

        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return Ok(result.Data);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> ConsultarPorId(int id)
    {
        var result = await _mediator.Send(new ConsultarProdutoQuery(id));

        if (!result.Success)
            return NotFound(new { error = result.Error });

        return Ok(result.Data);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarProdutoCommand command)
    {
        if (id != command.Id)
            return BadRequest(new { error = "ID da URL não corresponde ao ID do body" });

        var result = await _mediator.Send(command);

        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return NoContent();
    }

    [HttpPost("{id}/movimentar-estoque")]
    public async Task<IActionResult> MovimentarEstoque(int id, MovimentarEstoqueCommand command)
    {
        if (id != command.ProdutoId)
            return BadRequest(new { error = "ID da URL não corresponde ao ID do produto" });

        var result = await _mediator.Send(command);

        if (!result.Success)
            return BadRequest(new { error = result.Error });

        return Ok(new { message = "Estoque movimentado com sucesso" });
    }
}