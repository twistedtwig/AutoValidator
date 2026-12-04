using System;

namespace AutoValidator.Tests.Models
{
    public class CommandModel
    {
        public Guid Id { get; set; }
        public Guid? ParentId { get; set; }
        public string Name { get; set; }
        public int Seats { get; set; }
        public long Chips { get; set; }
        public decimal Stake { get; set; }
    }
}
