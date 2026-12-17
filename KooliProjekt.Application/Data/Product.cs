using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KooliProjekt.Application.Data
{
    public class Product
    {
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Name { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string Description { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string Photo { get; set; } = string.Empty;

        [Range(0, double.MaxValue)]
        public decimal BasePrice { get; set; }

        [Range(0, 100)]
        public decimal DiscountPercentage { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public IList<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    }
}
