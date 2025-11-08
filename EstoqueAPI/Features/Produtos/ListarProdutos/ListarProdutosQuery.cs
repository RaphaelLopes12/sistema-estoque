using EstoqueAPI.Common.Models;
using MediatR;

namespace EstoqueAPI.Features.Produtos.ListarProdutos;

public record ListarProdutosQuery(bool? ApenasAtivos = true) : IRequest<Result<List<ProdutoDto>>>;

public record ProdutoDto(
    int Id,
    string Nome,
    string? Descricao,
    decimal PrecoVenda,
    decimal PrecoCusto,
    int EstoqueAtual,
    int EstoqueMinimo,
    DateTime DataCadastro,
    bool Ativo
);