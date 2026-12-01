using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace AnimalSanctuary.Models
{
    public class Species
    {
        public int Id { get; set; }

        [Display(Name = "Species_NameUk", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Species_NameUk_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(50, MinimumLength = 2,
            ErrorMessageResourceName = "Val_Species_Name_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression(@"^[A-Za-z\u0400-\u04FF\u0027\u2019\u02BC\s\-]+$",
            ErrorMessageResourceName = "Val_Species_Name_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string NameUk { get; set; } = string.Empty;

        [Display(Name = "Species_NameEn", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Species_NameEn_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(50, MinimumLength = 2,
            ErrorMessageResourceName = "Val_Species_Name_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression(@"^[A-Za-z\u0400-\u04FF\u0027\u2019\u02BC\s\-]+$",
            ErrorMessageResourceName = "Val_Species_Name_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string NameEn { get; set; } = string.Empty;

        public string LocalizedName =>
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "uk"
                ? (string.IsNullOrWhiteSpace(NameUk) ? NameEn : NameUk)
                : (string.IsNullOrWhiteSpace(NameEn) ? NameUk : NameEn);
    }
}
