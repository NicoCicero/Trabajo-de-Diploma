using SeguroCotizador.Domain.Entities;
using SeguroCotizador.Domain.Enums;

namespace SeguroCotizador.Application.DTOs;

public sealed class QuoteRequestDto
{
    public string CustomerName { get; set; } = string.Empty;
    public CustomerType CustomerType { get; set; }
    public decimal PromotionalPercent { get; set; }
    public List<CoverageComponent> Coverages { get; set; } = new();
}
