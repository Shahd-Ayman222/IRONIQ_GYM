using Gym.Domain.Enums;

namespace Gym.Presentaion.Models;

// How each specialty looks on the public pages.
public record SpecialtyLook(string Icon, string Ar, string Text, string TextAr, string Image)
{
    public string Photo(int width) =>
        $"https://images.unsplash.com/photo-{Image}?w={width}&q=75&auto=format&fit=crop";

    public static SpecialtyLook Of(TrainerSpecialty specialty) => specialty switch
    {
        TrainerSpecialty.Bodybuilding => new("🏋️", "كمال أجسام", "Build muscle with barbells, dumbbells and machines.", "ابني عضلاتك بالبار والدمبل والأجهزة.", "1549060279-7e168fcee0c2"),
        TrainerSpecialty.WeightLoss => new("⚖️", "تخسيس", "Interval training that burns fat and builds stamina.", "تمارين متقطعة لحرق الدهون وزيادة التحمل.", "1637714409323-d5e6e9731252"),
        TrainerSpecialty.CrossTraining => new("🔁", "تمرين متنوع", "A different mix of exercises every week.", "تمارين متنوعة كل أسبوع.", "1431499012454-31a9601150c9"),
        TrainerSpecialty.CrossFit => new("🔥", "كروس فيت", "High-intensity strength and conditioning.", "قوة ولياقة بشدة عالية.", "1758875570185-eaed16371474"),
        TrainerSpecialty.Yoga => new("🧘", "يوجا", "Flexibility, balance and recovery.", "مرونة وتوازن واستشفاء.", "1764111585854-e447928a6eeb"),
        TrainerSpecialty.Pilates => new("🤾", "بيلاتس", "Core strength and better posture.", "تقوية عضلات البطن والظهر وتحسين القوام.", "1764111585854-e447928a6eeb"),
        TrainerSpecialty.Boxing => new("🥊", "ملاكمة", "Power, speed and focus.", "قوة وسرعة وتركيز.", "1671856129092-ef4f4c412186"),
        TrainerSpecialty.Kickboxing => new("🥋", "كيك بوكسينج", "Punches and kicks for full-body fitness.", "لكمات وركلات للياقة الجسم كله.", "1671856129092-ef4f4c412186"),
        TrainerSpecialty.Zumba => new("💃", "زومبا", "Dance your way to fitness.", "لياقة على المزيكا.", "1731325632687-51e90609e700"),
        _ => new("🤸", "لياقة عامة", "A simple start for every level.", "بداية سهلة لكل المستويات.", "1701826510650-c505cf56e2bf")
    };
}
