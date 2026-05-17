using SeguroCotizador.Domain.Interfaces;
namespace SeguroCotizador.Domain.Strategies;
public sealed class FlotaDiscountStrategy(decimal threshold = 100000m, decimal rate = 0.20m) : IDiscountStrategy
{
    public decimal CalculateDiscount(decimal grossAmount) => grossAmount > threshold ? grossAmount * rate : 0m;
}
