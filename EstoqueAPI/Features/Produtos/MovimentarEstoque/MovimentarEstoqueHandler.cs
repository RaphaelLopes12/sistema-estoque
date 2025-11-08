using EstoqueAPI.Common.Database;
using EstoqueAPI.Common.Models;
using FluentValidation;
using MediatR;

namespace EstoqueAPI.Features.Produtos.MovimentarEstoque;

public class MovimentarEstoqueHandler : IRequestHandler<MovimentarEstoqueCommand, Result>
{
    private readonly AppDbContext _context;
    private readonly IValidator<MovimentarEstoqueCommand> _validator;

    public MovimentarEstoqueHandler(AppDbContext context, IValidator<MovimentarEstoqueCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Result> Handle(MovimentarEstoqueCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result.Fail(errors);
        }

        var produto = await _context.Produtos.FindAsync(new object[] { request.ProdutoId }, cancellationToken);

        if (produto == null)
            return Result.Fail("Produto não encontrado");

        if (request.Tipo == TipoMovimentacao.Entrada)
        {
            produto.EstoqueAtual += request.Quantidade;
        }
        else
        {
            if (produto.EstoqueAtual < request.Quantidade)
                return Result.Fail("Estoque insuficiente");

            produto.EstoqueAtual -= request.Quantidade;
        }

        produto.DataAtualizacao = DateTime.UtcNow;
        await _context.SaveChangesAsync(cancellationToken);

        return Result.Ok();
    }
}