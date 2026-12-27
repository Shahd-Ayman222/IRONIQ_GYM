using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Entities
{
    public  class Membership
    {
        public int Id { get; set; } //pk
        public int MemberId { get; set; } //fk
        public int PlanId { get; set; } //fk 
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        // Navigation Properties
        public Member Member { get; set; } = null!;
        public Plan Plan { get; set; } = null!;

    }
}
