using System;
using System.Collections.Generic;
using System.Text;
using Gym.Domain.Enums;

namespace Gym.Domain.Entities
{
    public class Trainer:User
    {
        public TrainerSpecialty Specialty { get; set; }

        public DateOnly HireDate { get; set; }

        public string? PhotoPath { get; set; }

        public ICollection<TrainingSession> Sessions { get; set; }
            = new List<TrainingSession>();

    }
}
