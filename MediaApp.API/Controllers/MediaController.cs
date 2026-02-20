using MediaApp.Application.Features.Media.Commands.ApproveMedia;
using MediaApp.Application.Features.Media.Commands.RejectMedia;
using MediaApp.Application.Features.Media.Commands.UpdateMedia;
using MediaApp.Application.Features.Media.Commands.UploadMedia;
using MediaApp.Application.Features.Media.Queries.GetAllMediasForAdmin;
using MediaApp.Application.Features.Media.Queries.GetApprovedMedias;
using MediaApp.Application.Features.Media.Queries.GetMyMedias;
using MediaApp.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace MediaApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MediaController : ControllerBase
{
    private readonly IMediator _mediator;

    public MediaController(IMediator mediator)
        => _mediator = mediator;

    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    // ==========================================
    // USER ENDPOINTS
    // ==========================================

    /// <summary>
    /// Upload a new media file
    /// </summary>
    [HttpPost("upload")]
    [Authorize(Roles = "User")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Upload(
        [FromForm] UploadMediaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UploadMediaCommand(
            request.Title,
            request.Description,
            request.File,
            CurrentUserId);

        var mediaId = await _mediator.Send(command, cancellationToken);

        return CreatedAtAction(
            nameof(GetMyMedias),
            new { id = mediaId },
            new { id = mediaId, message = "Media uploaded successfully. Pending review." });
    }

    /// <summary>
    /// Update a pending or rejected media post
    /// Only allowed if status is Pending or Rejected
    /// If Rejected → status resets to Pending after update
    /// </summary>
    [HttpPut("{id:guid}/update")]
    [Authorize(Roles = "User")]
    [Consumes("multipart/form-data")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(
        Guid id,
        [FromForm] UpdateMediaRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateMediaCommand(
            id,
            request.Title,
            request.Description,
            request.File,       // optional
            CurrentUserId);

        await _mediator.Send(command, cancellationToken);

        return NoContent();
    }

    /// <summary>
    /// Get all media uploaded by the current user
    /// </summary>
    [HttpGet("my")]
    [Authorize(Roles = "User")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetMyMedias(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetMyMediasQuery(CurrentUserId), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// Get all approved media — visible to all users
    /// </summary>
    [HttpGet("feed")]
    [Authorize(Roles = "User")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFeed(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetApprovedMediasQuery(), cancellationToken);
        return Ok(result);
    }

    // ==========================================
    // ADMIN ENDPOINTS
    // ==========================================

    /// <summary>
    /// [ADMIN] Get all media with optional status filter
    /// </summary>
    [HttpGet("admin/all")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllMedias(
        [FromQuery] MediaStatus? status,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new GetAllMediasQuery(status), cancellationToken);
        return Ok(result);
    }

    /// <summary>
    /// [ADMIN] Approve a pending media
    /// </summary>
    [HttpPut("admin/{id:guid}/approve")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Approve(
        Guid id,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(new ApproveMediaCommand(id), cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// [ADMIN] Reject a pending media with a reason
    /// </summary>
    [HttpPut("admin/{id:guid}/reject")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Reject(
        Guid id,
        [FromBody] RejectMediaRequest request,
        CancellationToken cancellationToken)
    {
        await _mediator.Send(
            new RejectMediaCommand(id, request.Reason), cancellationToken);
        return NoContent();
    }
}

// ==========================================
// REQUEST MODELS
// ==========================================

public class UploadMediaRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IFormFile File { get; set; } = null!;
}

public class UpdateMediaRequest
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IFormFile? File { get; set; }   // optional
}

public class RejectMediaRequest
{
    public string Reason { get; set; } = string.Empty;
}