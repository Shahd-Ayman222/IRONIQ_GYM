using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Enums;
namespace Gym.Domain.Entities
{
    public class HealthRecord 
    {
        public int MemberId { get; set; } //foreign key and pk at same time
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public BloodType BloodType { get; set; }
        public string? Note { get; set; }
        public DateTime LastUpdate { get; set; }
        public Member Member { get; set; } = null!; 

    }
}
