using FluentValidation;

namespace MediaApp.Application.Features.Media.Commands.UpdateMedia;

public class UpdateMediaValidator : AbstractValidator<UpdateMediaCommand>
{
    private static readonly string[] AllowedMimeTypes =
        ["image/jpeg", "image/png", "image/gif", "video/mp4", "video/mpeg"];

    private static readonly string[] AllowedExtensions =
        [".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mpeg"];

    public UpdateMediaValidator()
    {
        RuleFor(x => x.MediaId)
            .NotEmpty().WithMessage("Media ID is required");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required")
            .MaximumLength(1000);

        RuleFor(x => x.UserId)
            .NotEmpty();

        // file is optional — only validate if provided
        When(x => x.File != null, () =>
        {
            RuleFor(x => x.File!)
                .Must(f => f.Length > 0)
                    .WithMessage("File cannot be empty")
                .Must(f => f.Length <= 50_000_000)
                    .WithMessage("File size must not exceed 50MB")
                .Must(f => AllowedMimeTypes.Contains(f.ContentType.ToLower()))
                    .WithMessage("Invalid file type. Only JPEG, PNG, GIF, MP4 allowed")
                .Must(f => AllowedExtensions.Contains(
                    Path.GetExtension(f.FileName).ToLower()))
                    .WithMessage("Invalid file extension");
        });
    }
}