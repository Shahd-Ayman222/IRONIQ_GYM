using System;
using System.Collections.Generic;
using System.Text;

namespace Gym.Domain.Entities
{
public class Category
{
        public int Id { get; set; }
        public string Name { get; set; } = null!;


        // Navigation Property: One-to-Many
        public ICollection<TrainingSession> Sessions { get; set; }
            = new List<TrainingSession>();
    }


}
