using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.AiCatalog.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/catalog")]
public sealed class CatalogController(IMediator mediator) : BaseController(mediator)
{
    [AllowAnonymous]
    [HttpGet("stores")]
    public async Task<IResult> GetStores(CancellationToken ct)
        => await SendAsync(new GetStoresQuery(), ct);

    [AllowAnonymous]
    [HttpGet("products")]
    public async Task<IResult> BrowseProducts([FromQuery] BrowseScrapedProductsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);
}