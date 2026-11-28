using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Products.Commands;
using GiftList.Application.Features.Products.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Authorize]
[Route("api/products")]
public sealed class ProductsController(IMediator mediator) : BaseController(mediator)
{
    [HttpPost]
    public async Task<IResult> Create([FromBody] CreateProductCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [HttpGet("mine")]
    public async Task<IResult> GetMine([FromQuery] GetMyProductsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);

    [HttpPut("{productId:guid}")]
    public async Task<IResult> Update(Guid productId, [FromBody] UpdateProductCommand command, CancellationToken ct)
        => await SendAsync(command with { ProductId = productId }, ct);

    [HttpPost("{productId:guid}/publish")]
    public async Task<IResult> Publish(Guid productId, CancellationToken ct)
        => await SendAsync(new PublishProductCommand(productId), ct);
  
    [HttpDelete("{productId:guid}")]
    public async Task<IResult> Delete(Guid productId, CancellationToken ct)
        => await SendAsync(new DeleteProductCommand(productId), ct);
    
    [AllowAnonymous]
    [HttpGet]
    public async Task<IResult> Browse([FromQuery] BrowseProductsQuery query, CancellationToken ct)
        => await SendAsync(query, ct);
    
    [HttpPut("{productId:guid}/categories")]
    public async Task<IResult> SetCategories(Guid productId, [FromBody] SetProductCategoriesBody body, CancellationToken ct)
        => await SendAsync(new SetProductCategoriesCommand(productId, body.CategoryIds), ct);
    
    public sealed record SetProductCategoriesBody(List<Guid> CategoryIds);
    
}