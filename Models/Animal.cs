using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace AnimalSanctuary.Models
{
    public class Animal
    {
        public int Id { get; set; }

        [Display(Name = "Animal_NameUk", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_NameUk_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(60, MinimumLength = 2,
            ErrorMessageResourceName = "Val_Animal_Name_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string NameUk { get; set; } = string.Empty;

        [Display(Name = "Animal_NameEn", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_NameEn_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(60, MinimumLength = 2,
            ErrorMessageResourceName = "Val_Animal_Name_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string NameEn { get; set; } = string.Empty;

        [Display(Name = "Animal_Species", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_Species_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [Range(1, int.MaxValue,
            ErrorMessageResourceName = "Val_Animal_Species_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        public int SpeciesId { get; set; }

        public Species? Species { get; set; }

        [Display(Name = "Animal_BreedUk", ResourceType = typeof(SharedResource))]
        [StringLength(60,
            ErrorMessageResourceName = "Val_Animal_Breed_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string? BreedUk { get; set; }

        [Display(Name = "Animal_BreedEn", ResourceType = typeof(SharedResource))]
        [StringLength(60,
            ErrorMessageResourceName = "Val_Animal_Breed_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string? BreedEn { get; set; }

        [Display(Name = "Animal_AgeMonths", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_Age_Range",
            ErrorMessageResourceType = typeof(SharedResource))]
        [Range(0, 600,
            ErrorMessageResourceName = "Val_Animal_Age_Range",
            ErrorMessageResourceType = typeof(SharedResource))]
        public int AgeMonths { get; set; }

        [Display(Name = "Animal_Gender", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_Gender_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression("^(Male|Female)$",
            ErrorMessageResourceName = "Val_Animal_Gender_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Display(Name = "Animal_HealthStatus", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_Health_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(30,
            ErrorMessageResourceName = "Val_Animal_Health_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string HealthStatus { get; set; } = string.Empty;

        [Display(Name = "Animal_IsSterilized", ResourceType = typeof(SharedResource))]
        public bool IsSterilized { get; set; }

        [Display(Name = "Animal_Status", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_Status_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression("^(Available|Reserved|Adopted)$",
            ErrorMessageResourceName = "Val_Animal_Status_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(20)]
        public string Status { get; set; } = string.Empty;

        [Display(Name = "Animal_DescriptionUk", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_DescriptionUk_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(1000, MinimumLength = 10,
            ErrorMessageResourceName = "Val_Animal_Description_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string DescriptionUk { get; set; } = string.Empty;

        [Display(Name = "Animal_DescriptionEn", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Animal_DescriptionEn_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(1000, MinimumLength = 10,
            ErrorMessageResourceName = "Val_Animal_Description_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string DescriptionEn { get; set; } = string.Empty;

        [Display(Name = "Animal_PhotoUrl", ResourceType = typeof(SharedResource))]
        [StringLength(300,
            ErrorMessageResourceName = "Val_Animal_PhotoUrl_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string? PhotoUrl { get; set; }

        [Display(Name = "Animal_CreatedAt", ResourceType = typeof(SharedResource))]
        public DateTime CreatedAt { get; set; }

        public double AgeYears => Math.Round(AgeMonths / 12.0, 1);

        private static bool IsUk =>
            CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "uk";

        public string LocalizedName =>
            IsUk
                ? (string.IsNullOrWhiteSpace(NameUk) ? NameEn : NameUk)
                : (string.IsNullOrWhiteSpace(NameEn) ? NameUk : NameEn);

        public string? LocalizedBreed =>
            IsUk
                ? (string.IsNullOrWhiteSpace(BreedUk) ? BreedEn : BreedUk)
                : (string.IsNullOrWhiteSpace(BreedEn) ? BreedUk : BreedEn);

        public string LocalizedDescription =>
            IsUk
                ? (string.IsNullOrWhiteSpace(DescriptionUk) ? DescriptionEn : DescriptionUk)
                : (string.IsNullOrWhiteSpace(DescriptionEn) ? DescriptionUk : DescriptionEn);
    }
}
