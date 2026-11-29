using FluentValidation;
using RetroGames.WebApi.ApiModels;

namespace RetroGames.WebApi.Validators;

public class AlterarSituacaoPedidoRequestValidator
    : AbstractValidator<AlterarSituacaoPedidoRequestApiModel>
{
    public AlterarSituacaoPedidoRequestValidator()
    {
        RuleFor(modelo => modelo.IdSituacao)
            .GreaterThan(0)
            .WithMessage("Informe a situação.");
    }
}