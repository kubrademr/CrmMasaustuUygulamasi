using System;

namespace CrmMasaustuUygulamasi.Models
{
    public class Activity
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string ActivityType { get; set; } = " ";
        public string Description { get; set; } = " ";
        public DateTime ActivityDate { get; set; }
    }
}