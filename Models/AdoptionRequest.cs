using System.ComponentModel.DataAnnotations;

namespace AnimalSanctuary.Models
{
    public class AdoptionRequest
    {
        public int Id { get; set; }

        [Display(Name = "Req_Animal", ResourceType = typeof(SharedResource))]
        public int AnimalId { get; set; }

        public Animal? Animal { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;

        public ApplicationUser? User { get; set; }

        [Display(Name = "Req_RequestType", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Req_Type_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression("^(Adoption|Visit)$",
            ErrorMessageResourceName = "Val_Req_Type_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(20)]
        public string RequestType { get; set; } = string.Empty;

        [Display(Name = "Req_PhoneNumber", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Req_Phone_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [Phone(ErrorMessageResourceName = "Val_Req_Phone_Invalid",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(30, MinimumLength = 7,
            ErrorMessageResourceName = "Val_Req_Phone_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string PhoneNumber { get; set; } = string.Empty;

        [Display(Name = "Req_HousingType", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Req_Housing_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression("^(Apartment|House)$",
            ErrorMessageResourceName = "Val_Req_Housing_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(20)]
        public string HousingType { get; set; } = string.Empty;

        [Display(Name = "Req_HasOtherPets", ResourceType = typeof(SharedResource))]
        public bool HasOtherPets { get; set; }

        [Display(Name = "Req_PreferredVisitDate", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Req_Date_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [DataType(DataType.Date)]
        [FutureDate]
        public DateTime PreferredVisitDate { get; set; }

        [Display(Name = "Req_ApplicantComment", ResourceType = typeof(SharedResource))]
        [StringLength(500,
            ErrorMessageResourceName = "Val_Req_Comment_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string? ApplicantComment { get; set; }

        [Display(Name = "Req_ManagerComment", ResourceType = typeof(SharedResource))]
        [StringLength(500,
            ErrorMessageResourceName = "Val_Req_ManagerComment_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string? ManagerComment { get; set; }

        [Display(Name = "Req_Status", ResourceType = typeof(SharedResource))]
        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        [Display(Name = "Req_CreatedAt", ResourceType = typeof(SharedResource))]
        public DateTime CreatedAt { get; set; }
    }
}
