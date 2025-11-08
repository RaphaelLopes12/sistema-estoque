using EstoqueAPI.Common.Database;
using EstoqueAPI.Common.Models;
using FluentValidation;
using MediatR;

namespace EstoqueAPI.Features.Produtos.AtualizarProduto;

public class AtualizarProdutoHandler : IRequestHandler<AtualizarProdutoCommand, Result>
{
    private readonly AppDbContext _context;
    private readonly IValidator<AtualizarProdutoCommand> _validator;

    public AtualizarProdutoHandler(AppDbContext context, IValidator<AtualizarProdutoCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Result> Handle(AtualizarProdutoCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result.Fail(errors);
        }

        var produto = await _context.Produtos.FindAsync(new object[] { request.Id }, cancellationToken);

        if (produto == null)
            return Result.Fail("Produto não encontrado");

        produto.Nome = request.Nome;
        produto.Descricao = request.Descricao;
        produto.PrecoVenda = request.PrecoVenda;
        produto.PrecoCusto = request.PrecoCusto;
        produto.EstoqueMinimo = request.EstoqueMinimo;
        produto.DataAtualizacao = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}