using FluentValidation;
using ProductService.Application.Dto;
using ProductService.Application.Exceptions;
using ProductService.Application.Interfaces.Repositories;
using ProductService.Application.Interfaces.Services;
using ProductService.Application.Options;
using ProductService.Application.Validation;
using Microsoft.Extensions.Options;

namespace ProductService.Application.Services
{
    public class ImageService : IImageService
    {
        private readonly IImageRepository _repository;
        private readonly IValidator<ImageUploadDto> _validator;
        private readonly ImageStorageOptions _options;

        public ImageService(IImageRepository repository, IValidator<ImageUploadDto> validator, IOptions<ImageStorageOptions> options)
        {
            _repository = repository;
            _validator = validator;
            _options = options.Value;
        }

        public async Task<string> SaveImageAsync(Stream fileStream, string fileName)
        {
            var dto = new ImageUploadDto
            {
                FileStream = fileStream,
                FileName = fileName
            };

            ValidationGuard.Validate(dto, _validator);

            if (!Directory.Exists(_options.ImagePath))
                Directory.CreateDirectory(_options.ImagePath);

            var extension = Path.GetExtension(fileName);
            var uniqueName = Guid.NewGuid() + extension;
            var fullPath = Path.Combine(_options.ImagePath, uniqueName);

            try
            {
                await _repository.SaveAsync(fileStream, fullPath);
            }
            catch (IOException ex)
            {
                throw new InfrastructureOperationException("File save", ex);
            }

            return $"{_options.RequestPath}/{uniqueName}";
        }
    }
}
