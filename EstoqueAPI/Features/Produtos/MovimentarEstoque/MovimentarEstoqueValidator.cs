using FluentValidation;

namespace EstoqueAPI.Features.Produtos.MovimentarEstoque;

public class MovimentarEstoqueValidator : AbstractValidator<MovimentarEstoqueCommand>
{
    public MovimentarEstoqueValidator()
    {
        RuleFor(x => x.ProdutoId)
            .GreaterThan(0).WithMessage("ID do produto inválido");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("Quantidade deve ser maior que zero");

        RuleFor(x => x.Observacao)
            .MaximumLength(500).WithMessage("Observação deve ter no máximo 500 caracteres");
    }
}