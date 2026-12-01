using AnimalSanctuary.Controllers;
using AnimalSanctuary.Models;
using AnimalSanctuary.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace AnimalSanctuary.Tests.Controllers
{
    public class SpeciesControllerTests
    {
        [Fact]
        public void Create_ValidModel_SavesAndRedirects_InvalidModel_DoesNot()
        {
            var context = TestHelpers.CreateContext();
            var controller = new SpeciesController(context, new FakeLocalizer());
            TestHelpers.SetupController(controller, "admin", "Administrator");

            controller.ModelState.AddModelError("NameUk", "Required");
            Assert.IsType<ViewResult>(controller.Create(new Species()));
            Assert.Empty(context.Species);

            controller.ModelState.Clear();
            Assert.IsType<RedirectToActionResult>(controller.Create(new Species { NameUk = "Папуга", NameEn = "Parrot" }));
            Assert.Single(context.Species);
        }
    }
}
