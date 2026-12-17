using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.DTO
{
    public class UserSubscriptionDto
    {
        public int Id { get; set; }
        public string PlanName { get; set; } = string.Empty;
        public SubscriptionLevel Level { get; set; } = SubscriptionLevel.Free;
        public decimal Price { get; set; }
        public DateTime StartedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public bool IsActive { get; set; }
    }
}
