using Gym.Domain.Enums;

namespace Gym.Presentaion.Models;

// Ready-made session titles for each specialty. The admin can still type another one.
public static class SessionTitles
{
    public static string[] For(TrainerSpecialty specialty) => specialty switch
    {
        TrainerSpecialty.Bodybuilding => ["Chest & Back", "Leg Day", "Shoulders & Arms", "Full Body Strength"],
        TrainerSpecialty.WeightLoss => ["Fat Burn", "HIIT Cardio", "Cardio Circuit"],
        TrainerSpecialty.CrossTraining => ["Full Body Circuit", "Endurance Mix", "Core & Conditioning"],
        TrainerSpecialty.CrossFit => ["CrossFit Basics", "Workout of the Day", "Power & Lifting"],
        TrainerSpecialty.Yoga => ["Morning Yoga", "Stretch & Relax", "Power Yoga"],
        TrainerSpecialty.Pilates => ["Pilates Basics", "Core Pilates", "Posture & Flexibility"],
        TrainerSpecialty.Boxing => ["Boxing Basics", "Pads & Bag Work", "Boxing Conditioning"],
        TrainerSpecialty.Kickboxing => ["Kickboxing Basics", "Kicks & Combos", "Cardio Kickboxing"],
        TrainerSpecialty.Zumba => ["Zumba Party", "Zumba Beginners", "Dance Cardio"],
        _ => ["Beginner Fitness", "Full Body Workout", "Mobility & Core"]
    };
}
