using EstoqueAPI.Common.Models;
using EstoqueAPI.Features.Produtos.ListarProdutos;
using MediatR;

namespace EstoqueAPI.Features.Produtos.ConsultarProduto;

public record ConsultarProdutoQuery(int Id) : IRequest<Result<ProdutoDto>>;