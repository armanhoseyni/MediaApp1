using FluentValidation;

namespace MediaApp.Application.Features.Media.Commands.UploadMedia;

public class UploadMediaValidator : AbstractValidator<UploadMediaCommand>
{
    // ✅ whitelist allowed MIME types
    private static readonly string[] AllowedMimeTypes =
        ["image/jpeg", "image/png", "image/gif", "video/mp4", "video/mpeg"];

    // ✅ whitelist allowed extensions
    private static readonly string[] AllowedExtensions =
        [".jpg", ".jpeg", ".png", ".gif", ".mp4", ".mpeg"];

    public UploadMediaValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .NotEmpty()
            .MaximumLength(1000);

        RuleFor(x => x.File)
            .NotNull().WithMessage("File is required")

            // ✅ check file size max 50MB
            .Must(f => f.Length > 0)
                .WithMessage("File cannot be empty")
            .Must(f => f.Length <= 50_000_000)
                .WithMessage("File size must not exceed 50MB")

            // ✅ check MIME type from content-type header
            .Must(f => AllowedMimeTypes.Contains(f.ContentType.ToLower()))
                .WithMessage("Invalid file type. Only JPEG, PNG, GIF, MP4 allowed")

            // ✅ check actual file extension
            .Must(f => AllowedExtensions.Contains(
                Path.GetExtension(f.FileName).ToLower()))
                .WithMessage("Invalid file extension");
    }
}