using System.Globalization;
using System.Resources;

namespace AnimalSanctuary
{
    public class SharedResource
    {
        private static readonly ResourceManager Manager =
            new ResourceManager("AnimalSanctuary.Resources.SharedResource", typeof(SharedResource).Assembly);

        private static string Text(string key)
        {
            try
            {
                return Manager.GetString(key, CultureInfo.CurrentUICulture) ?? key;
            }
            catch (MissingManifestResourceException)
            {
                return key;
            }
        }

        public static string App_Name => Text("App_Name");

        public static string App_Tagline => Text("App_Tagline");

        public static string Nav_Catalog => Text("Nav_Catalog");

        public static string Nav_About => Text("Nav_About");

        public static string Nav_Support => Text("Nav_Support");

        public static string Nav_Contact => Text("Nav_Contact");

        public static string Nav_Favorites => Text("Nav_Favorites");

        public static string Nav_ManagerPanel => Text("Nav_ManagerPanel");

        public static string Nav_AnimalCards => Text("Nav_AnimalCards");

        public static string Nav_SpeciesDirectory => Text("Nav_SpeciesDirectory");

        public static string Nav_Applications => Text("Nav_Applications");

        public static string Nav_Users => Text("Nav_Users");

        public static string Nav_MyApplications => Text("Nav_MyApplications");

        public static string Nav_Logout => Text("Nav_Logout");

        public static string Nav_Login => Text("Nav_Login");

        public static string Nav_Register => Text("Nav_Register");

        public static string Nav_SignedInAs => Text("Nav_SignedInAs");

        public static string Nav_ToggleNav => Text("Nav_ToggleNav");

        public static string Nav_Language => Text("Nav_Language");

        public static string Lang_Uk => Text("Lang_Uk");

        public static string Lang_En => Text("Lang_En");

        public static string Common_Save => Text("Common_Save");

        public static string Common_SaveChanges => Text("Common_SaveChanges");

        public static string Common_Cancel => Text("Common_Cancel");

        public static string Common_Delete => Text("Common_Delete");

        public static string Common_Edit => Text("Common_Edit");

        public static string Common_Details => Text("Common_Details");

        public static string Common_BackToList => Text("Common_BackToList");

        public static string Common_BackToCatalog => Text("Common_BackToCatalog");

        public static string Common_Search => Text("Common_Search");

        public static string Common_Reset => Text("Common_Reset");

        public static string Common_Actions => Text("Common_Actions");

        public static string Common_All => Text("Common_All");

        public static string Common_Yes => Text("Common_Yes");

        public static string Common_No => Text("Common_No");

        public static string Common_None => Text("Common_None");

        public static string Common_SortBy => Text("Common_SortBy");

        public static string Common_NewestFirst => Text("Common_NewestFirst");

        public static string Common_ByName => Text("Common_ByName");

        public static string Common_YoungestFirst => Text("Common_YoungestFirst");

        public static string Common_Optional => Text("Common_Optional");

        public static string Common_Close => Text("Common_Close");

        public static string Common_Years => Text("Common_Years");

        public static string Common_Months => Text("Common_Months");

        public static string Common_Process => Text("Common_Process");

        public static string Common_Role => Text("Common_Role");

        public static string Common_Phone => Text("Common_Phone");

        public static string Common_Email => Text("Common_Email");

        public static string Common_Registered => Text("Common_Registered");

        public static string Common_CannotUndo => Text("Common_CannotUndo");

        public static string Home_Title => Text("Home_Title");

        public static string Hero_TitleLine1 => Text("Hero_TitleLine1");

        public static string Hero_TitleLine2 => Text("Hero_TitleLine2");

        public static string Hero_Lead => Text("Hero_Lead");

        public static string Hero_FindFriend => Text("Hero_FindFriend");

        public static string Stat_TotalAnimals => Text("Stat_TotalAnimals");

        public static string Stat_Available => Text("Stat_Available");

        public static string Stat_Adopted => Text("Stat_Adopted");

        public static string Stat_Species => Text("Stat_Species");

        public static string Catalog_Kicker => Text("Catalog_Kicker");

        public static string Catalog_Title => Text("Catalog_Title");

        public static string Catalog_AddAnimal => Text("Catalog_AddAnimal");

        public static string Catalog_FoundFormat => Text("Catalog_FoundFormat");

        public static string Catalog_Empty => Text("Catalog_Empty");

        public static string Filter_SearchPlaceholder => Text("Filter_SearchPlaceholder");

        public static string Filter_AllSpecies => Text("Filter_AllSpecies");

        public static string Gender_Male => Text("Gender_Male");

        public static string Gender_Female => Text("Gender_Female");

        public static string Gender_Select => Text("Gender_Select");

        public static string Health_Healthy => Text("Health_Healthy");

        public static string Health_UnderTreatment => Text("Health_UnderTreatment");

        public static string Health_Recovered => Text("Health_Recovered");

        public static string Health_Select => Text("Health_Select");

        public static string Status_Available => Text("Status_Available");

        public static string Status_Reserved => Text("Status_Reserved");

        public static string Status_Adopted => Text("Status_Adopted");

        public static string Status_Select => Text("Status_Select");

        public static string Species_Select => Text("Species_Select");

        public static string Help_Kicker => Text("Help_Kicker");

        public static string Help_Title => Text("Help_Title");

        public static string Help_Adopt_Title => Text("Help_Adopt_Title");

        public static string Help_Adopt_Text => Text("Help_Adopt_Text");

        public static string Help_Volunteer_Title => Text("Help_Volunteer_Title");

        public static string Help_Volunteer_Text => Text("Help_Volunteer_Text");

        public static string Help_Donate_Title => Text("Help_Donate_Title");

        public static string Help_Donate_Text => Text("Help_Donate_Text");

        public static string Card_Sterilized => Text("Card_Sterilized");

        public static string Card_NotSterilized => Text("Card_NotSterilized");

        public static string Animal_Name => Text("Animal_Name");

        public static string Animal_Species => Text("Animal_Species");

        public static string Animal_Breed => Text("Animal_Breed");

        public static string Animal_AgeMonths => Text("Animal_AgeMonths");

        public static string Animal_Age => Text("Animal_Age");

        public static string Animal_Gender => Text("Animal_Gender");

        public static string Animal_HealthStatus => Text("Animal_HealthStatus");

        public static string Animal_IsSterilized => Text("Animal_IsSterilized");

        public static string Animal_Status => Text("Animal_Status");

        public static string Animal_Description => Text("Animal_Description");

        public static string Animal_PhotoUrl => Text("Animal_PhotoUrl");

        public static string Animal_PhotoFile => Text("Animal_PhotoFile");

        public static string Animal_CreatedAt => Text("Animal_CreatedAt");

        public static string Animals_Index_Title => Text("Animals_Index_Title");

        public static string Animals_Index_Subtitle => Text("Animals_Index_Subtitle");

        public static string Animals_Index_Empty => Text("Animals_Index_Empty");

        public static string Animals_Create_Title => Text("Animals_Create_Title");

        public static string Animals_Create_Subtitle => Text("Animals_Create_Subtitle");

        public static string Animals_Edit_Title => Text("Animals_Edit_Title");

        public static string Animals_Edit_Subtitle => Text("Animals_Edit_Subtitle");

        public static string Animals_Delete_Title => Text("Animals_Delete_Title");

        public static string Animals_Delete_Subtitle => Text("Animals_Delete_Subtitle");

        public static string Animals_Details_AddedOn => Text("Animals_Details_AddedOn");

        public static string Animals_Details_ApplyButton => Text("Animals_Details_ApplyButton");

        public static string Animals_Details_LoginToApply => Text("Animals_Details_LoginToApply");

        public static string Animals_Details_OnlyRegistered => Text("Animals_Details_OnlyRegistered");

        public static string Animals_Details_Closed => Text("Animals_Details_Closed");

        public static string Animals_Details_AddFavorite => Text("Animals_Details_AddFavorite");

        public static string Animals_Details_LoginFavorite => Text("Animals_Details_LoginFavorite");

        public static string Animals_Photo_Hint => Text("Animals_Photo_Hint");

        public static string Animals_Photo_Current => Text("Animals_Photo_Current");

        public static string Animals_Photo_Replace => Text("Animals_Photo_Replace");

        public static string Animals_PhotoUrl_Hint => Text("Animals_PhotoUrl_Hint");

        public static string Species_Title => Text("Species_Title");

        public static string Species_Subtitle => Text("Species_Subtitle");

        public static string Species_Add => Text("Species_Add");

        public static string Species_Create_Subtitle => Text("Species_Create_Subtitle");

        public static string Species_Edit_Title => Text("Species_Edit_Title");

        public static string Species_Edit_Subtitle => Text("Species_Edit_Subtitle");

        public static string Species_Delete_Title => Text("Species_Delete_Title");

        public static string Species_Delete_Subtitle => Text("Species_Delete_Subtitle");

        public static string Species_Details_Title => Text("Species_Details_Title");

        public static string Species_NameUk => Text("Species_NameUk");

        public static string Species_NameEn => Text("Species_NameEn");

        public static string Species_AnimalsInCatalog => Text("Species_AnimalsInCatalog");

        public static string Species_AnimalsCount => Text("Species_AnimalsCount");

        public static string Species_ShowInCatalog => Text("Species_ShowInCatalog");

        public static string Species_HasAnimals => Text("Species_HasAnimals");

        public static string Species_DeleteRefused => Text("Species_DeleteRefused");

        public static string Species_Placeholder_Uk => Text("Species_Placeholder_Uk");

        public static string Species_Placeholder_En => Text("Species_Placeholder_En");

        public static string Req_RequestType => Text("Req_RequestType");

        public static string Req_PhoneNumber => Text("Req_PhoneNumber");

        public static string Req_HousingType => Text("Req_HousingType");

        public static string Req_HasOtherPets => Text("Req_HasOtherPets");

        public static string Req_PreferredVisitDate => Text("Req_PreferredVisitDate");

        public static string Req_ApplicantComment => Text("Req_ApplicantComment");

        public static string Req_ManagerComment => Text("Req_ManagerComment");

        public static string Req_Status => Text("Req_Status");

        public static string Req_CreatedAt => Text("Req_CreatedAt");

        public static string Req_Applicant => Text("Req_Applicant");

        public static string Req_Animal => Text("Req_Animal");

        public static string Req_Type => Text("Req_Type");

        public static string Req_Housing => Text("Req_Housing");

        public static string Req_VisitDate => Text("Req_VisitDate");

        public static string Type_Adoption => Text("Type_Adoption");

        public static string Type_AdoptionShort => Text("Type_AdoptionShort");

        public static string Type_Visit => Text("Type_Visit");

        public static string Type_VisitShort => Text("Type_VisitShort");

        public static string Type_Select => Text("Type_Select");

        public static string Housing_Apartment => Text("Housing_Apartment");

        public static string Housing_House => Text("Housing_House");

        public static string Housing_Select => Text("Housing_Select");

        public static string ReqStatus_Pending => Text("ReqStatus_Pending");

        public static string ReqStatus_Approved => Text("ReqStatus_Approved");

        public static string ReqStatus_Rejected => Text("ReqStatus_Rejected");

        public static string Req_Create_Title => Text("Req_Create_Title");

        public static string Req_Create_Subtitle => Text("Req_Create_Subtitle");

        public static string Req_Create_BackToProfile => Text("Req_Create_BackToProfile");

        public static string Req_Create_Submit => Text("Req_Create_Submit");

        public static string Req_Create_CommentPlaceholder => Text("Req_Create_CommentPlaceholder");

        public static string Req_Manage_Title => Text("Req_Manage_Title");

        public static string Req_Manage_Subtitle => Text("Req_Manage_Subtitle");

        public static string Req_Manage_PendingBadge => Text("Req_Manage_PendingBadge");

        public static string Req_Manage_Empty => Text("Req_Manage_Empty");

        public static string Req_Manage_Review => Text("Req_Manage_Review");

        public static string Req_Manage_ReviewTitle => Text("Req_Manage_ReviewTitle");

        public static string Req_Manage_Approve => Text("Req_Manage_Approve");

        public static string Req_Manage_Reject => Text("Req_Manage_Reject");

        public static string Req_Manage_CommentPlaceholder => Text("Req_Manage_CommentPlaceholder");

        public static string Req_Manage_CommentLabel => Text("Req_Manage_CommentLabel");

        public static string Req_Manage_HasOtherPets => Text("Req_Manage_HasOtherPets");

        public static string Req_Manage_NoOtherPets => Text("Req_Manage_NoOtherPets");

        public static string Req_My_Title => Text("Req_My_Title");

        public static string Req_My_Subtitle => Text("Req_My_Subtitle");

        public static string Req_My_Empty => Text("Req_My_Empty");

        public static string Req_My_Feedback => Text("Req_My_Feedback");

        public static string Req_My_RegisteredOn => Text("Req_My_RegisteredOn");

        public static string Req_My_BrowseCatalog => Text("Req_My_BrowseCatalog");

        public static string Req_Success => Text("Req_Success");

        public static string Req_Closed => Text("Req_Closed");

        public static string Fav_Title => Text("Fav_Title");

        public static string Fav_Subtitle => Text("Fav_Subtitle");

        public static string Fav_Empty => Text("Fav_Empty");

        public static string Fav_FindMore => Text("Fav_FindMore");

        public static string Fav_Toggle => Text("Fav_Toggle");

        public static string Users_Title => Text("Users_Title");

        public static string Users_Subtitle => Text("Users_Subtitle");

        public static string Users_User => Text("Users_User");

        public static string Users_Action => Text("Users_Action");

        public static string Users_MakeManager => Text("Users_MakeManager");

        public static string Users_RevokeManager => Text("Users_RevokeManager");

        public static string Users_RoleAdmin => Text("Users_RoleAdmin");

        public static string Users_RoleManager => Text("Users_RoleManager");

        public static string Users_RoleUser => Text("Users_RoleUser");

        public static string Users_AdminLocked => Text("Users_AdminLocked");

        public static string Acc_FirstName => Text("Acc_FirstName");

        public static string Acc_LastName => Text("Acc_LastName");

        public static string Acc_Email => Text("Acc_Email");

        public static string Acc_Phone => Text("Acc_Phone");

        public static string Acc_Password => Text("Acc_Password");

        public static string Acc_ConfirmPassword => Text("Acc_ConfirmPassword");

        public static string Acc_RememberMe => Text("Acc_RememberMe");

        public static string Acc_ShowPassword => Text("Acc_ShowPassword");

        public static string Login_Title => Text("Login_Title");

        public static string Login_Subtitle => Text("Login_Subtitle");

        public static string Login_NoAccount => Text("Login_NoAccount");

        public static string Login_CreateOne => Text("Login_CreateOne");

        public static string Login_Invalid => Text("Login_Invalid");

        public static string Login_Demo => Text("Login_Demo");

        public static string Register_Title => Text("Register_Title");

        public static string Register_Subtitle => Text("Register_Subtitle");

        public static string Register_HasAccount => Text("Register_HasAccount");

        public static string Register_SignIn => Text("Register_SignIn");

        public static string Denied_Title => Text("Denied_Title");

        public static string Denied_Text => Text("Denied_Text");

        public static string Denied_Home => Text("Denied_Home");

        public static string About_Title => Text("About_Title");

        public static string About_Lead => Text("About_Lead");

        public static string About_Shelter_Title => Text("About_Shelter_Title");

        public static string About_Shelter_P1 => Text("About_Shelter_P1");

        public static string About_Shelter_P2 => Text("About_Shelter_P2");

        public static string About_How_Title => Text("About_How_Title");

        public static string About_How_1 => Text("About_How_1");

        public static string About_How_2 => Text("About_How_2");

        public static string About_How_3 => Text("About_How_3");

        public static string About_How_4 => Text("About_How_4");

        public static string About_Faq_Title => Text("About_Faq_Title");

        public static string About_Faq_Kicker => Text("About_Faq_Kicker");

        public static string About_Faq_Q1 => Text("About_Faq_Q1");

        public static string About_Faq_A1 => Text("About_Faq_A1");

        public static string About_Faq_Q2 => Text("About_Faq_Q2");

        public static string About_Faq_A2 => Text("About_Faq_A2");

        public static string About_Faq_Q3 => Text("About_Faq_Q3");

        public static string About_Faq_A3 => Text("About_Faq_A3");

        public static string Support_Title => Text("Support_Title");

        public static string Support_Lead => Text("Support_Lead");

        public static string Support_Money_Title => Text("Support_Money_Title");

        public static string Support_Money_Text => Text("Support_Money_Text");

        public static string Support_Money_Purpose => Text("Support_Money_Purpose");

        public static string Support_Supplies_Title => Text("Support_Supplies_Title");

        public static string Support_Supplies_Text => Text("Support_Supplies_Text");

        public static string Support_Item_Food => Text("Support_Item_Food");

        public static string Support_Item_Medicine => Text("Support_Item_Medicine");

        public static string Support_Item_Blankets => Text("Support_Item_Blankets");

        public static string Support_Item_Bowls => Text("Support_Item_Bowls");

        public static string Support_Item_Toys => Text("Support_Item_Toys");

        public static string Support_Item_Litter => Text("Support_Item_Litter");

        public static string Support_Item_Leashes => Text("Support_Item_Leashes");

        public static string Support_Volunteer_Title => Text("Support_Volunteer_Title");

        public static string Support_Volunteer_1 => Text("Support_Volunteer_1");

        public static string Support_Volunteer_2 => Text("Support_Volunteer_2");

        public static string Support_Volunteer_3 => Text("Support_Volunteer_3");

        public static string Support_Volunteer_4 => Text("Support_Volunteer_4");

        public static string Support_ContactButton => Text("Support_ContactButton");

        public static string Support_Kicker => Text("Support_Kicker");

        public static string Contact_Title => Text("Contact_Title");

        public static string Contact_Lead => Text("Contact_Lead");

        public static string Contact_Kicker => Text("Contact_Kicker");

        public static string Contact_Address => Text("Contact_Address");

        public static string Contact_AddressValue => Text("Contact_AddressValue");

        public static string Contact_Hours => Text("Contact_Hours");

        public static string Contact_HoursValue => Text("Contact_HoursValue");

        public static string Contact_Notice => Text("Contact_Notice");

        public static string Error_Title => Text("Error_Title");

        public static string Error_Heading => Text("Error_Heading");

        public static string Error_RequestId => Text("Error_RequestId");

        public static string Privacy_Title => Text("Privacy_Title");

        public static string Privacy_Text => Text("Privacy_Text");

        public static string Val_Animal_Name_Required => Text("Val_Animal_Name_Required");

        public static string Val_Animal_Name_Length => Text("Val_Animal_Name_Length");

        public static string Val_Animal_Breed_Length => Text("Val_Animal_Breed_Length");

        public static string Val_Animal_Species_Required => Text("Val_Animal_Species_Required");

        public static string Val_Animal_Age_Range => Text("Val_Animal_Age_Range");

        public static string Val_Animal_Gender_Required => Text("Val_Animal_Gender_Required");

        public static string Val_Animal_Gender_Regex => Text("Val_Animal_Gender_Regex");

        public static string Val_Animal_Health_Required => Text("Val_Animal_Health_Required");

        public static string Val_Animal_Health_Length => Text("Val_Animal_Health_Length");

        public static string Val_Animal_Status_Required => Text("Val_Animal_Status_Required");

        public static string Val_Animal_Status_Regex => Text("Val_Animal_Status_Regex");

        public static string Val_Animal_Description_Required => Text("Val_Animal_Description_Required");

        public static string Val_Animal_Description_Length => Text("Val_Animal_Description_Length");

        public static string Val_Animal_PhotoUrl_Length => Text("Val_Animal_PhotoUrl_Length");

        public static string Val_Photo_Extension => Text("Val_Photo_Extension");

        public static string Val_Photo_Size => Text("Val_Photo_Size");

        public static string Val_Species_NameUk_Required => Text("Val_Species_NameUk_Required");

        public static string Val_Species_NameEn_Required => Text("Val_Species_NameEn_Required");

        public static string Val_Species_Name_Length => Text("Val_Species_Name_Length");

        public static string Val_Species_Name_Regex => Text("Val_Species_Name_Regex");

        public static string Val_Req_Type_Required => Text("Val_Req_Type_Required");

        public static string Val_Req_Type_Regex => Text("Val_Req_Type_Regex");

        public static string Val_Req_Phone_Required => Text("Val_Req_Phone_Required");

        public static string Val_Req_Phone_Invalid => Text("Val_Req_Phone_Invalid");

        public static string Val_Req_Phone_Length => Text("Val_Req_Phone_Length");

        public static string Val_Req_Housing_Required => Text("Val_Req_Housing_Required");

        public static string Val_Req_Housing_Regex => Text("Val_Req_Housing_Regex");

        public static string Val_Req_Date_Required => Text("Val_Req_Date_Required");

        public static string Val_Req_Date_Future => Text("Val_Req_Date_Future");

        public static string Val_Req_Comment_Length => Text("Val_Req_Comment_Length");

        public static string Val_Req_ManagerComment_Length => Text("Val_Req_ManagerComment_Length");

        public static string Val_Acc_FirstName_Required => Text("Val_Acc_FirstName_Required");

        public static string Val_Acc_LastName_Required => Text("Val_Acc_LastName_Required");

        public static string Val_Acc_Name_Length => Text("Val_Acc_Name_Length");

        public static string Val_Acc_Name_Regex => Text("Val_Acc_Name_Regex");

        public static string Val_Acc_Email_Required => Text("Val_Acc_Email_Required");

        public static string Val_Acc_Email_Invalid => Text("Val_Acc_Email_Invalid");

        public static string Val_Acc_Phone_Invalid => Text("Val_Acc_Phone_Invalid");

        public static string Val_Acc_Password_Required => Text("Val_Acc_Password_Required");

        public static string Val_Acc_Password_Length => Text("Val_Acc_Password_Length");

        public static string Val_Acc_Confirm_Required => Text("Val_Acc_Confirm_Required");

        public static string Val_Acc_Confirm_Compare => Text("Val_Acc_Confirm_Compare");

        public static string Req_Manage_ApprovedMsg => Text("Req_Manage_ApprovedMsg");

        public static string Req_Manage_RejectedMsg => Text("Req_Manage_RejectedMsg");

        public static string Animal_NameUk => Text("Animal_NameUk");

        public static string Animal_NameEn => Text("Animal_NameEn");

        public static string Animal_BreedUk => Text("Animal_BreedUk");

        public static string Animal_BreedEn => Text("Animal_BreedEn");

        public static string Animal_DescriptionUk => Text("Animal_DescriptionUk");

        public static string Animal_DescriptionEn => Text("Animal_DescriptionEn");

        public static string Val_Animal_NameUk_Required => Text("Val_Animal_NameUk_Required");

        public static string Val_Animal_NameEn_Required => Text("Val_Animal_NameEn_Required");

        public static string Val_Animal_DescriptionUk_Required => Text("Val_Animal_DescriptionUk_Required");

        public static string Val_Animal_DescriptionEn_Required => Text("Val_Animal_DescriptionEn_Required");

        public static string Val_Binding_Required => Text("Val_Binding_Required");

        public static string Val_Binding_Invalid => Text("Val_Binding_Invalid");
    }
}
