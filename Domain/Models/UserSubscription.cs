using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class UserSubscription
    {
        public int Id { get; set; }
        public DateTime StartedAtUtc { get; set; }
        public DateTime ExpiresAtUtc { get; set; }
        public int SubscriptionPlanId { get; set; }
        public SubscriptionPlan SubscriptionPlan { get; set; } = null!;
        public string UserId { get; set;} = string.Empty;
        public User User { get; set; } = null!;
    }
}
