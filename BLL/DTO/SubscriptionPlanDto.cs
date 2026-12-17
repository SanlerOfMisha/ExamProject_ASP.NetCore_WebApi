using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTO
{
    public class SubscriptionPlanDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public SubscriptionLevel Level { get; set; } = SubscriptionLevel.Free;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
    }
}
