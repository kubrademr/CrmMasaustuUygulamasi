using System;

namespace CrmApi.Models
{
    public class Contact
    {
        public int Id { get; set; }
        public int CustomerId { get; set; }
        public string ContactName { get; set; } = " ";
        public string Note { get; set; } = " ";
        public DateTime ContactDate { get; set; }
    }
}