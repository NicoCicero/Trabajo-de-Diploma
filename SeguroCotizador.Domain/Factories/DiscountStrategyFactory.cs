using SeguroCotizador.Domain.Enums;
using SeguroCotizador.Domain.Interfaces;
using SeguroCotizador.Domain.Strategies;

namespace SeguroCotizador.Domain.Factories;

public static class DiscountStrategyFactory
{
    public static IDiscountStrategy Create(CustomerType customerType, decimal promotionalPercent = 0m)
        => customerType switch
        {
            CustomerType.Particular => new ParticularDiscountStrategy(),
            CustomerType.Empresa => new EmpresaDiscountStrategy(),
            CustomerType.Flota => new FlotaDiscountStrategy(),
            CustomerType.Promocional => new PromocionalDiscountStrategy(promotionalPercent),
            _ => throw new NotSupportedException($"Tipo de cliente no soportado: {customerType}")
        };
}
