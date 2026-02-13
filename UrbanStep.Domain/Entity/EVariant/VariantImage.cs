using UrbanStep.Domain.Entity.EProduct;

namespace UrbanStep.Domain.Entity.EVariant
{
    public class VariantImage
    {
        public int Id { get; set; } //id của VariantImage
        public int VariantId { get; set; }

        // Lưu đường dẫn tương đối, vd: /uploads/variants/12/xxx.jpg
        public string Path { get; set; } = string.Empty;

        public string Url { get; set; }
        public int SortOrder { get; set; }
        public string DescriptionImg { get; set; }

        public ProductVariant Variant { get; set; }
        public static VariantImage Create(int variantId, string path,
                            string url, int sortOrder, string descriptionImg)
        {
            return new VariantImage
            {
                VariantId = variantId,
                Path = path,
                Url = url,
                SortOrder = sortOrder,
                DescriptionImg = descriptionImg
            };
        }
    }
}
