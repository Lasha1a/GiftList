using GiftList.Api.Controllers.Base;
using GiftList.Application.Common.Abstractions.Mediators;
using GiftList.Application.Features.Categories.Commands;
using GiftList.Application.Features.Categories.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiftList.Api.Controllers;

[Route("api/categories")]
public sealed class CategoriesController(IMediator mediator) : BaseController(mediator)
{
    [AllowAnonymous]
    [HttpGet]
    public async Task<IResult> GetAll(CancellationToken ct)
        => await SendAsync(new GetCategoriesQuery(), ct);

    [AllowAnonymous]
    [HttpGet("{categoryId:guid}")]
    public async Task<IResult> GetById(Guid categoryId, CancellationToken ct)
        => await SendAsync(new GetCategoryByIdQuery(categoryId), ct);

    [Authorize]
    [HttpPost]
    public async Task<IResult> Create([FromBody] CreateCategoryCommand command, CancellationToken ct)
        => await SendAsync(command, ct);

    [Authorize]
    [HttpPut("{categoryId:guid}")]
    public async Task<IResult> Update(Guid categoryId, [FromBody] UpdateCategoryCommand command, CancellationToken ct)
        => await SendAsync(command with { CategoryId = categoryId }, ct);

    [Authorize]
    [HttpDelete("{categoryId:guid}")]
    public async Task<IResult> Delete(Guid categoryId, CancellationToken ct)
        => await SendAsync(new DeleteCategoryCommand(categoryId), ct);
}