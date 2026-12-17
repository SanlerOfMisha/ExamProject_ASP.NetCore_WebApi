using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Domain.Models
{
    public class Currency
    {
        [JsonPropertyName("ccy")]
        public string Ccy { get; set; } = string.Empty;

        [JsonPropertyName("base_ccy")]
        public string BaseCcy { get; set; } = string.Empty;

        [JsonPropertyName("buy")]
        public string Buy { get; set; } = string.Empty;

        [JsonPropertyName("sale")]
        public string Sale { get; set; } = string.Empty;
    }
}
