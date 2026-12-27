using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Entities
{
   public class Booking
    {
        public int Id { get; set; }

        public int MemberId { get; set; }

        public int SessionId { get; set; }

        public DateTime BookingDate { get; set; }

        public bool IsAttended { get; set; } = false;

        // The member's rating of the trainer, 1 to 5.
        public int? Rating { get; set; }
        public string? Comment { get; set; }

        //// Navigation Properties
        public Member Member { get; set; } = null!;
        public TrainingSession Session { get; set; } = null!;
    }
}
