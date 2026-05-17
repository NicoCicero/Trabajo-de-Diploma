using SeguroCotizador.Domain.Interfaces;
namespace SeguroCotizador.Domain.Strategies;
public sealed class EmpresaDiscountStrategy : IDiscountStrategy { public decimal CalculateDiscount(decimal grossAmount) => grossAmount * 0.10m; }
