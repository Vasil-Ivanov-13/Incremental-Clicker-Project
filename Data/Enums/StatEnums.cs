using System.ComponentModel.DataAnnotations;

namespace WebProject.Data.Enums
{
    public enum StatEnums
    {
        [Display(Name = "Health", Description = "Damage sustain.")]
        Hitpoints = 0,
        [Display(Name = "Damage", Description = "Increased base damage output.")]
        BaseDamage = 1,
        [Display(Name = "Strength", Description = "Increased dice rolls.")]
        Strength = 2,
        [Display(Name = "Armour", Description = "Reduced incoming damage.")]
        DamageReduction = 3,

    }
}
