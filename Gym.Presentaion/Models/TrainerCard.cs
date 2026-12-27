using Gym.Domain.Entities;

namespace Gym.Presentaion.Models;

// What the public pages show about a trainer. No email or phone here.
public record TrainerCard(Trainer Trainer, double? Average, int Ratings,
    List<string> Comments, List<TrainingSession> Upcoming);
