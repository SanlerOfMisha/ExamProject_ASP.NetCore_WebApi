using Domain.Enums;

namespace EFDIExample.Contracts
{
    public class MovieRequest
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Genre { get; set; } = string.Empty;
        public string Director { get; set; } = string.Empty;
        public string PosterUrl { get; set; } = string.Empty;
        public string MovieUrl { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public SubscriptionLevel RequiredSubscriptionLevel { get; set; } = SubscriptionLevel.Free;
    }
}
