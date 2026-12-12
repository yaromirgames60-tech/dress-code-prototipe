using Microsoft.AspNetCore.Mvc;
using SvoyStil.Api.DTOs;
using SvoyStil.Api.Services;

namespace SvoyStil.Api.Controllers;

[ApiController]
[Route("api/profile")]
public sealed class ProfileController(ProfileService service) : ControllerBase
{
    [HttpGet]
    public Task<UserProfileDto> Get(CancellationToken ct) => service.GetAsync(ct);

    [HttpPut]
    public Task<UserProfileDto> Update([FromBody] UpdateProfileRequest req, CancellationToken ct)
        => service.UpdateAsync(req, ct);
}

[ApiController]
[Route("api/wardrobe")]
public sealed class WardrobeController(WardrobeService service) : ControllerBase
{
    [HttpGet]
    public Task<List<WardrobeItemDto>> List([FromQuery] string? category, CancellationToken ct)
        => service.ListAsync(category, ct);

    [HttpPost]
    [RequestSizeLimit(10_485_760)]
    public Task<WardrobeItemDto> Create([FromForm] CreateWardrobeItemRequest req, IFormFile? image, CancellationToken ct)
        => service.CreateAsync(req, image, ct);

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<WardrobeItemDto>> Update(Guid id, [FromBody] CreateWardrobeItemRequest req, CancellationToken ct)
    {
        var updated = await service.UpdateAsync(id, req, ct);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => await service.DeleteAsync(id, ct) ? NoContent() : NotFound();

    [HttpPost("analyze")]
    [RequestSizeLimit(10_485_760)]
    public Task<ImageAnalysisResultDto> Analyze(IFormFile file, CancellationToken ct)
        => service.AnalyzeImageAsync(file, ct);
}

[ApiController]
[Route("api/outfits")]
public sealed class OutfitsController(OutfitService service) : ControllerBase
{
    [HttpGet]
    public Task<List<OutfitDto>> List([FromQuery] bool favoritesOnly = false, CancellationToken ct = default)
        => service.ListAsync(favoritesOnly, ct);

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<OutfitDto>> GetById(Guid id, CancellationToken ct)
    {
        var outfit = await service.GetByIdAsync(id, ct);
        return outfit == null ? NotFound() : Ok(outfit);
    }

    [HttpPost("generate")]
    public Task<OutfitDto> Generate([FromBody] GenerateOutfitRequest req, CancellationToken ct)
        => service.GenerateAsync(req, ct);

    [HttpPost("{id:guid}/favorite")]
    public async Task<ActionResult<OutfitDto>> ToggleFavorite(Guid id, CancellationToken ct)
    {
        var updated = await service.ToggleFavoriteAsync(id, ct);
        return updated == null ? NotFound() : Ok(updated);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
        => await service.DeleteAsync(id, ct) ? NoContent() : NotFound();
}

[ApiController]
[Route("api/stylist")]
public sealed class StylistController(StylistService service) : ControllerBase
{
    [HttpGet("chat")]
    public Task<List<ChatMessageDto>> GetHistory(CancellationToken ct) => service.GetHistoryAsync(ct);

    [HttpPost("chat")]
    public Task<ChatMessageDto> Chat([FromBody] StylistChatRequest req, CancellationToken ct)
        => service.SendMessageAsync(req, ct);
}

[ApiController]
[Route("api/try-on")]
public sealed class TryOnController(TryOnService service) : ControllerBase
{
    [HttpPost]
    [RequestSizeLimit(10_485_760)]
    public Task<TryOnResponseDto> Run([FromForm] Guid outfitId, IFormFile userPhoto, [FromForm] bool consentGiven, CancellationToken ct)
        => service.RunTryOnAsync(outfitId, userPhoto, consentGiven, ct);
}

[ApiController]
[Route("api/history")]
public sealed class HistoryController(OutfitService outfits, StylistService stylist) : ControllerBase
{
    [HttpGet]
    public async Task<HistoryResponseDto> Get(CancellationToken ct)
    {
        var allOutfits = await outfits.ListAsync(false, ct);
        var messages = await stylist.GetHistoryAsync(ct);
        return new HistoryResponseDto(allOutfits, messages, allOutfits.Count, allOutfits.Count(o => o.IsFavorite));
    }
}
