using FluentValidation;
using ProductService.Application.Dto;

namespace ProductService.Application.Validation
{
    public class ImageUploadValidator : AbstractValidator<ImageUploadDto>
    {
        public ImageUploadValidator()
        {
            RuleFor(x => x.FileStream)
                .NotNull().WithMessage("No file");

            RuleFor(x => x.FileName)
                .NotEmpty().WithMessage("Upload file name")
                .Must(name => Path.GetExtension(name) != string.Empty)
                .WithMessage("No extension");

            RuleFor(x => x.FileName)
                .Must(name => new[] { ".jpg", ".jpeg", ".png",".webm" }
                    .Contains(Path.GetExtension(name).ToLower()))
                .WithMessage("alowed JPG/PNG/WEBM");
        }
    }
}
