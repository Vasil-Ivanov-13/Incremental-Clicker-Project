using System.ComponentModel.DataAnnotations;

namespace WebProject.Data.Enums
{
    public enum ItemTypeEnums
    {
        [Display(Name = "Weapon", Description = "Deal damage.")]
        Weapon = 0,
        [Display(Name = "Armour", Description = "Damage reduction.")]
        Armour = 1,
        [Display(Name = "Ring", Description = "Bling.")]
        Ring = 2,
    }
}
