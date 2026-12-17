using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace KooliProjekt.Application.Data
{
    public static class OrderStatus
    {
        public const string Pending = "Pending";
        public const string Paid = "Paid";
        public const string Delivered = "Delivered";
    }

    public class Order
    {
        public int Id { get; set; }

        [Required, MaxLength(25)]
        public string Status { get; set; } = OrderStatus.Pending;

        public int? UserId { get; set; }
        public User User { get; set; }

        public IList<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
    }
}
