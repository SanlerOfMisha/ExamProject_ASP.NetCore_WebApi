using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class SubscriptionPlan
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public SubscriptionLevel Level { get; set; }
        public decimal Price { get; set; }
        public int DurationDays { get; set; }
        public List<UserSubscription> Subscriptions { get; set; } = new List<UserSubscription>();
    }
}
