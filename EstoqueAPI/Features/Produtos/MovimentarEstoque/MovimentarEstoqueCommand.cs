using EstoqueAPI.Common.Models;
using MediatR;

namespace EstoqueAPI.Features.Produtos.MovimentarEstoque;

public record MovimentarEstoqueCommand(
    int ProdutoId,
    int Quantidade,
    TipoMovimentacao Tipo,
    string? Observacao
) : IRequest<Result>;

public enum TipoMovimentacao
{
    Entrada = 1,
    Saida = 2
}