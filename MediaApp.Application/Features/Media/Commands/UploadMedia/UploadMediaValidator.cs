using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediaApp.Application.Features.Media.Commands.UploadMedia
{
    public class UploadMediaValidator : AbstractValidator<UploadMediaCommand>
    {
        private static readonly string[] AllowedTypes =
            ["image/jpeg", "image/png", "image/gif", "video/mp4", "video/mpeg"];

        public UploadMediaValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required")
                .MaximumLength(200);

            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Description is required")
                .MaximumLength(1000);

            RuleFor(x => x.File)
                .NotNull().WithMessage("File is required")
                .Must(f => f.Length <= 50_000_000)
                    .WithMessage("File size must not exceed 50MB")
                .Must(f => AllowedTypes.Contains(f.ContentType))
                    .WithMessage("Only JPEG, PNG, GIF, MP4 files are allowed");

            RuleFor(x => x.UserId)
                .NotEmpty();
        }
    }
}
