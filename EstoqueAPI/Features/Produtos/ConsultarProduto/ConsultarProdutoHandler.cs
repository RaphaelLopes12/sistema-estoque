using EstoqueAPI.Common.Database;
using EstoqueAPI.Common.Models;
using EstoqueAPI.Features.Produtos.ListarProdutos;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EstoqueAPI.Features.Produtos.ConsultarProduto;

public class ConsultarProdutoHandler : IRequestHandler<ConsultarProdutoQuery, Result<ProdutoDto>>
{
    private readonly AppDbContext _context;

    public ConsultarProdutoHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<ProdutoDto>> Handle(ConsultarProdutoQuery request, CancellationToken cancellationToken)
    {
        var produto = await _context.Produtos
            .Where(p => p.Id == request.Id)
            .Select(p => new ProdutoDto(
                p.Id,
                p.Nome,
                p.Descricao,
                p.PrecoVenda,
                p.PrecoCusto,
                p.EstoqueAtual,
                p.EstoqueMinimo,
                p.DataCadastro,
                p.Ativo
            ))
            .FirstOrDefaultAsync(cancellationToken);

        if (produto == null)
            return Result<ProdutoDto>.Fail("Produto não encontrado");

        return Result<ProdutoDto>.Ok(produto);
    }
}