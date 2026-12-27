using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Enums;

namespace Gym.Domain.Entities
{
public class TrainingSession
 {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public int CategoryId { get; set; }
        public Hall Hall { get; set; }

        // Navigation Properties
        public Trainer Trainer { get; set; } = null!;
        public Category Category { get; set; } = null!;
        public ICollection<Booking> Bookings { get; set; }
            = new List<Booking>();
        }

    }

