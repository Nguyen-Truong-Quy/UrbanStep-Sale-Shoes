using Microsoft.AspNetCore.Http;

namespace UrbanStep.Application.UseCaseDTO.VariantImage_DTO.CreateVariantImage
{
    public sealed class CreateVariantImageForm
    {
        public int VariantId { get; set; }
        public int SortOrder { get; set; } = 0;
        public string? DescriptionImg { get; set; }
        public IFormFile File { get; set; } = null!;
    }
}
