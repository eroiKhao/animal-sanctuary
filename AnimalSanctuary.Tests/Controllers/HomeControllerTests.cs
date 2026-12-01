using AnimalSanctuary.Controllers;
using AnimalSanctuary.Models;
using AnimalSanctuary.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace AnimalSanctuary.Tests.Controllers
{
    public class HomeControllerTests
    {
        private static HomeController CreateSut()
        {
            var context = TestHelpers.CreateContext();
            var controller = new HomeController(context);
            TestHelpers.SetupController(controller);

            context.Species.AddRange(TestHelpers.MakeSpecies(1, "Собака", "Dog"), TestHelpers.MakeSpecies(2, "Кіт", "Cat"));

            var rex = TestHelpers.MakeAnimal(1, "Available", 1);
            rex.AgeMonths = 36; rex.CreatedAt = DateTime.Now.AddDays(-3);

            var mila = TestHelpers.MakeAnimal(2, "Available", 2);
            mila.NameUk = "Міла"; mila.NameEn = "Mila"; mila.Gender = "Female"; mila.AgeMonths = 6;
            mila.CreatedAt = DateTime.Now.AddDays(-2);

            var barsik = TestHelpers.MakeAnimal(3, "Adopted", 2);
            barsik.NameUk = "Барсик"; barsik.NameEn = "Barsik"; barsik.AgeMonths = 12;
            barsik.CreatedAt = DateTime.Now.AddDays(-1);

            context.Animals.AddRange(rex, mila, barsik);
            context.SaveChanges();
            return controller;
        }

        private static List<Animal> ModelOf(IActionResult result) =>
            Assert.IsAssignableFrom<List<Animal>>(Assert.IsType<ViewResult>(result).Model);

        [Fact]
        public void Index_SearchByNameInEitherLanguage_FindsAnimal()
        {
            var controller = CreateSut();

            Assert.Equal(2, Assert.Single(ModelOf(controller.Index("Міла", null, null!, null!, null!))).Id);
            Assert.Equal(3, Assert.Single(ModelOf(controller.Index("Barsik", null, null!, null!, null!))).Id);
        }

        [Fact]
        public void Index_CombinedSpeciesAndGenderFilters_AreAppliedTogether()
        {
            var controller = CreateSut();

            var model = ModelOf(controller.Index(null!, 2, "Male", null!, null!));

            Assert.Equal(3, Assert.Single(model).Id);
        }

        [Fact]
        public void Index_SortByAge_ReturnsYoungestFirst()
        {
            var controller = CreateSut();

            var model = ModelOf(controller.Index(null!, null, null!, null!, "age"));

            Assert.Equal(new[] { 2, 3, 1 }, model.Select(a => a.Id).ToArray());
        }
    }
}
