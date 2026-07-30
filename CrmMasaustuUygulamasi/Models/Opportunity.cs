using System;

namespace CrmMasaustuUygulamasi.Models
{
    public class Opportunity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string Title { get; set; } = " ";
        public decimal Amount { get; set; }
        public string Status { get; set; } = " ";   
        public DateTime? ExpectedCloseDate { get; set; }
    }
}