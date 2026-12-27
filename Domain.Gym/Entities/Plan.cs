using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Entities
{
    public class Plan
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string? Description { get; set; }

        public int DurationDays { get; set; }

        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;

        public bool IsDeleted { get; set; } = false;

        public DateTime? DeletedAt { get; set; }

        // Navigation Property: One-to-Many
        public ICollection<Membership> Memberships { get; set; }
            = new List<Membership>();
    }
}
