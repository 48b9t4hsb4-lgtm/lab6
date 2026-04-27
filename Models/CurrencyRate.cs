using System;
using System.Collections.Generic;
using System.Text;

namespace lab6.Models
{
    public class CurrencyRate
    {
        public int CurrencyCodeA { get; set; }
        public int CurrencyCodeB { get; set; }
        public long Date { get; set; }
        public decimal? RateSell { get; set; }
        public decimal? RateBuy { get; set; }
        public decimal? RateCross { get; set; }
    }
}
