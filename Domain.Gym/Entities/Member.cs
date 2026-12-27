using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Entities
{
    public class Member:User
    {
        public DateOnly JoinDate { get; set; }

        public string? PhotoPath { get; set; }

        public HealthRecord? HealthRecord { get; set; }

        public ICollection<Membership> Memberships { get; set; }
            = new List<Membership>();

        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();

    }
}
