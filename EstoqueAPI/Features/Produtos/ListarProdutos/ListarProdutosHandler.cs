using EstoqueAPI.Common.Database;
using EstoqueAPI.Common.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace EstoqueAPI.Features.Produtos.ListarProdutos;

public class ListarProdutosHandler : IRequestHandler<ListarProdutosQuery, Result<List<ProdutoDto>>>
{
    private readonly AppDbContext _context;

    public ListarProdutosHandler(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<ProdutoDto>>> Handle(ListarProdutosQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Produtos.AsQueryable();

        if (request.ApenasAtivos == true)
        {
            query = query.Where(p => p.Ativo);
        }

        var produtos = await query
            .OrderBy(p => p.Nome)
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
            .ToListAsync(cancellationToken);

        return Result<List<ProdutoDto>>.Ok(produtos);
    }
}