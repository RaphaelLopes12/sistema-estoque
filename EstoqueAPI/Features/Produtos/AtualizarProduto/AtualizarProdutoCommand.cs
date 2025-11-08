using EstoqueAPI.Common.Models;
using MediatR;

namespace EstoqueAPI.Features.Produtos.AtualizarProduto;

public record AtualizarProdutoCommand(
    int Id,
    string Nome,
    string? Descricao,
    decimal PrecoVenda,
    decimal PrecoCusto,
    int EstoqueMinimo
) : IRequest<Result>;