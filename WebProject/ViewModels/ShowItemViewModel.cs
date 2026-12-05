using System.ComponentModel.DataAnnotations;

namespace WebProject.ViewModels
{
    public class ShowItemViewModel
    {

        [Display(Name = "Name")]
        public string Name { get; set; } = null!;

        [Display(Name = "Primary Stat")]
        public int ItemPrimaryStat { get; set; }

        [Display(Name = "Secondary Stat")]
        public int ItemSecondaryStat { get; set; }

        public int CurrentLevel { get; set; } 
        public int MaxLevel { get; set; }
    }
}
