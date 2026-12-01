using System.ComponentModel.DataAnnotations;
using AnimalSanctuary.Models;
using AnimalSanctuary.Tests.Helpers;

namespace AnimalSanctuary.Tests.Models
{
    public class ModelTests
    {
        private static bool IsValid(object model) =>
            Validator.TryValidateObject(model, new ValidationContext(model), new List<ValidationResult>(), true);


        [Fact]
        public void Animal_Valid_PassesValidation()
        {
            Assert.True(IsValid(TestHelpers.MakeAnimal()));
        }

        [Fact]
        public void Animal_InvalidGenderStatusAndAge_FailsValidation()
        {
            var badGender = TestHelpers.MakeAnimal(); badGender.Gender = "Other";
            var badStatus = TestHelpers.MakeAnimal(); badStatus.Status = "Unknown";
            var tooOld = TestHelpers.MakeAnimal(); tooOld.AgeMonths = 601;
            var negative = TestHelpers.MakeAnimal(); negative.AgeMonths = -1;

            Assert.False(IsValid(badGender));
            Assert.False(IsValid(badStatus));
            Assert.False(IsValid(tooOld));
            Assert.False(IsValid(negative));
        }

        [Fact]
        public void Animal_AgeBoundaries_AreAccepted()
        {
            var min = TestHelpers.MakeAnimal(); min.AgeMonths = 0;
            var max = TestHelpers.MakeAnimal(); max.AgeMonths = 600;

            Assert.True(IsValid(min));
            Assert.True(IsValid(max));
        }

        [Fact]
        public void Animal_AgeYears_ConvertsMonthsAndRounds()
        {
            var animal = TestHelpers.MakeAnimal();

            animal.AgeMonths = 18;
            Assert.Equal(1.5, animal.AgeYears);

            animal.AgeMonths = 20; // 1.666... -> 1.7
            Assert.Equal(1.7, animal.AgeYears);
        }

        [Fact]
        public void Animal_LocalizedName_FollowsCultureAndFallsBack()
        {
            var animal = TestHelpers.MakeAnimal();

            using (new CultureScope("uk")) Assert.Equal("Рекс", animal.LocalizedName);
            using (new CultureScope("en")) Assert.Equal("Rex", animal.LocalizedName);

            animal.NameUk = "  ";
            using (new CultureScope("uk")) Assert.Equal("Rex", animal.LocalizedName);
        }


        [Fact]
        public void Species_NameRegex_AcceptsLettersAndRejectsDigitsAndSymbols()
        {
            Assert.True(IsValid(TestHelpers.MakeSpecies(1, "Морська свинка", "Guinea-pig")));
            Assert.False(IsValid(TestHelpers.MakeSpecies(1, "Собака123", "Dog")));
            Assert.False(IsValid(TestHelpers.MakeSpecies(1, "Собака", "Dog!")));
        }


        [Fact]
        public void FutureDate_PastIsInvalid_TodayAndFutureAreValid()
        {
            var attribute = new FutureDateAttribute();

            Assert.False(attribute.IsValid(DateTime.Today.AddDays(-1)));
            Assert.True(attribute.IsValid(DateTime.Today));
            Assert.True(attribute.IsValid(DateTime.Today.AddDays(1)));
        }

        [Fact]
        public void FutureDate_NullAndUnparsableString_AreLeftToOtherValidators()
        {
            var attribute = new FutureDateAttribute();

            Assert.True(attribute.IsValid(null));
            Assert.True(attribute.IsValid("not a date"));
        }


        [Fact]
        public void AdoptionRequest_Valid_PassesValidation()
        {
            Assert.True(IsValid(TestHelpers.MakeRequest()));
        }

        [Fact]
        public void AdoptionRequest_InvalidTypeHousingPhoneOrDate_FailsValidation()
        {
            var badType = TestHelpers.MakeRequest(); badType.RequestType = "Buy";
            var badHousing = TestHelpers.MakeRequest(); badHousing.HousingType = "Castle";
            var shortPhone = TestHelpers.MakeRequest(); shortPhone.PhoneNumber = "12345";
            var pastDate = TestHelpers.MakeRequest(); pastDate.PreferredVisitDate = DateTime.Today.AddDays(-1);

            Assert.False(IsValid(badType));
            Assert.False(IsValid(badHousing));
            Assert.False(IsValid(shortPhone));
            Assert.False(IsValid(pastDate));
        }
    }
}
