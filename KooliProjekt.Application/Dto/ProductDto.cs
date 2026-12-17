namespace KooliProjekt.Application.Dto
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Photo { get; set; } = string.Empty;
        private decimal _price;
        public decimal Price
        {
            get => _price;
            set => _price = decimal.Round(value, 2);
        }
        public decimal DiscountPercentage { get; set; }
        public string CategoryName { get; set; } = string.Empty;
    }
}
