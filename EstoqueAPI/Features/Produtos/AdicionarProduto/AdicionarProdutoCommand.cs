using EstoqueAPI.Common.Models;
using MediatR;

namespace EstoqueAPI.Features.Produtos.AdicionarProduto;

public record AdicionarProdutoCommand(
    string Nome,
    string? Descricao,
    decimal PrecoVenda,
    decimal PrecoCusto,
    int EstoqueMinimo
) : IRequest<Result<int>>;