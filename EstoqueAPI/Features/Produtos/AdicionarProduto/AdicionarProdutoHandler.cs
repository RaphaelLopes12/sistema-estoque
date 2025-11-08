using EstoqueAPI.Common.Database;
using EstoqueAPI.Common.Models;
using FluentValidation;
using MediatR;

namespace EstoqueAPI.Features.Produtos.AdicionarProduto;

public class AdicionarProdutoHandler : IRequestHandler<AdicionarProdutoCommand, Result<int>>
{
    private readonly AppDbContext _context;
    private readonly IValidator<AdicionarProdutoCommand> _validator;

    public AdicionarProdutoHandler(AppDbContext context, IValidator<AdicionarProdutoCommand> validator)
    {
        _context = context;
        _validator = validator;
    }

    public async Task<Result<int>> Handle(AdicionarProdutoCommand request, CancellationToken cancellationToken)
    {
        var validationResult = await _validator.ValidateAsync(request, cancellationToken);
        if (!validationResult.IsValid)
        {
            var errors = string.Join(", ", validationResult.Errors.Select(e => e.ErrorMessage));
            return Result<int>.Fail(errors);
        }

        var produto = new Produto
        {
            Nome = request.Nome,
            Descricao = request.Descricao,
            PrecoVenda = request.PrecoVenda,
            PrecoCusto = request.PrecoCusto,
            EstoqueMinimo = request.EstoqueMinimo,
            EstoqueAtual = 0,
            DataCadastro = DateTime.UtcNow,
            Ativo = true
        };

        _context.Produtos.Add(produto);
        await _context.SaveChangesAsync(cancellationToken);

        return Result<int>.Ok(produto.Id);
    }
}