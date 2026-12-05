using System.ComponentModel.DataAnnotations;
using WebProject.Data.Enums;

namespace WebProject.ViewModels
{
    public class ShowPlayerViewModel
    {

        [Display(Name = "Name")]
        public string Name { get; set; } = null!;

        [Display(Name = "Class")]
        public ClassEnums CharacterClass { get; set; }

        [Display(Name = "Health")]
        public int Health { get; set; }

        [Display(Name = "Strength")]
        public int Strength { get; set; }

        [Display(Name = "Base Damage")]
        public int BaseDamage { get; set; }
        [Display(Name = "Damage Reduction")]
        public int DamageReduction { get; set; }

        [Display(Name = "Level")]
        public int Level { get; set; }

        [Display(Name = "Experience")]
        public int Experience { get; set; }

        [Display(Name = "Gold")]
        public int Gold { get; set; }
    }
}
