using System;

namespace CrmMasaustuUygulamasi.Models
{
    public class CrmTask
    {
        public int Id { get; set; }
        public int? CustomerId { get; set; }
        public string Title { get; set; } = " ";
        public DateTime? DueDate { get; set; }
        public bool IsDone { get; set; }
    }
}