using SeguroCotizador.Application.DTOs;
using SeguroCotizador.Application.Interfaces;
using SeguroCotizador.Domain.Entities;
using SeguroCotizador.Domain.Factories;

namespace SeguroCotizador.Application.Services;

public sealed class QuoteService(IQuoteRepository quoteRepository)
{
    private readonly IQuoteRepository _quoteRepository = quoteRepository;
    public Quote GenerateAndSaveQuote(QuoteRequestDto request)
    {
        var strategy = DiscountStrategyFactory.Create(request.CustomerType, request.PromotionalPercent);
        var quote = new Quote(request.CustomerName, request.CustomerType, request.Coverages, strategy);
        _quoteRepository.Save(quote);
        return quote;
    }
}
