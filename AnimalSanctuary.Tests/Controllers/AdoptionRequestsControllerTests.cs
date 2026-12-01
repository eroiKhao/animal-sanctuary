using AnimalSanctuary.Controllers;
using AnimalSanctuary.Models;
using AnimalSanctuary.Tests.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AnimalSanctuary.Tests.Controllers
{
    public class AdoptionRequestsControllerTests
    {
        private static (AdoptionRequestsController controller, ApplicationDbContext context) CreateSut(
            string userId = "user-1", params string[] roles)
        {
            var context = TestHelpers.CreateContext();
            var userManager = TestHelpers.CreateUserManagerMock(userId);
            var controller = new AdoptionRequestsController(context, userManager.Object, new FakeLocalizer());
            TestHelpers.SetupController(controller, userId, roles);
            return (controller, context);
        }

        private static async Task SeedAsync(ApplicationDbContext context, string animalStatus = "Available")
        {
            context.Users.Add(new ApplicationUser { Id = "user-1", UserName = "user1@test.com" });
            context.Species.Add(TestHelpers.MakeSpecies());
            context.Animals.Add(TestHelpers.MakeAnimal(status: animalStatus));
            await context.SaveChangesAsync();
        }

        [Fact]
        public async Task Create_AnimalNotAvailable_RedirectsWithErrorAndSavesNothing()
        {
            var (controller, context) = CreateSut();
            await SeedAsync(context, "Reserved");

            var result = await controller.Create(TestHelpers.MakeRequest());

            var redirect = Assert.IsType<RedirectToActionResult>(result);
            Assert.Equal("Details", redirect.ActionName);
            Assert.True(controller.TempData.ContainsKey("RequestError"));
            Assert.Empty(context.AdoptionRequests);
        }

        [Fact]
        public async Task Create_ValidModel_SavesPendingRequestForCurrentUser()
        {
            var (controller, context) = CreateSut("user-1");
            await SeedAsync(context);
            // клієнт намагається підмінити UserId і Status
            var model = TestHelpers.MakeRequest(id: 0, userId: "hacker", status: "Approved");

            await controller.Create(model);

            var saved = await context.AdoptionRequests.SingleAsync();
            Assert.Equal("user-1", saved.UserId);
            Assert.Equal("Pending", saved.Status);
        }

        [Fact]
        public async Task UpdateStatus_ApproveAdoption_ReservesAnimal()
        {
            var (controller, context) = CreateSut(roles: "Manager");
            await SeedAsync(context);
            context.AdoptionRequests.Add(TestHelpers.MakeRequest(type: "Adoption"));
            await context.SaveChangesAsync();

            await controller.UpdateStatus(1, "Approved", "Чекаємо вас");

            Assert.Equal("Approved", (await context.AdoptionRequests.FindAsync(1))!.Status);
            Assert.Equal("Reserved", (await context.Animals.FindAsync(1))!.Status);
        }

        [Fact]
        public async Task UpdateStatus_ApproveVisit_KeepsAnimalAvailable()
        {
            var (controller, context) = CreateSut(roles: "Manager");
            await SeedAsync(context);
            context.AdoptionRequests.Add(TestHelpers.MakeRequest(type: "Visit"));
            await context.SaveChangesAsync();

            await controller.UpdateStatus(1, "Approved", null);

            Assert.Equal("Available", (await context.Animals.FindAsync(1))!.Status);
        }

        [Fact]
        public async Task UpdateStatus_InvalidDecision_ReturnsBadRequest()
        {
            var (controller, context) = CreateSut(roles: "Manager");
            await SeedAsync(context);
            context.AdoptionRequests.Add(TestHelpers.MakeRequest());
            await context.SaveChangesAsync();

            var result = await controller.UpdateStatus(1, "Hacked", null);

            Assert.IsType<BadRequestResult>(result);
            Assert.Equal("Pending", (await context.AdoptionRequests.FindAsync(1))!.Status);
        }

        [Fact]
        public async Task Manage_StatusFilter_ReturnsOnlyMatchingRequests()
        {
            var (controller, context) = CreateSut(roles: "Manager");
            await SeedAsync(context);
            context.AdoptionRequests.AddRange(
                TestHelpers.MakeRequest(1, status: "Pending"),
                TestHelpers.MakeRequest(2, status: "Approved"),
                TestHelpers.MakeRequest(3, status: "Pending"));
            await context.SaveChangesAsync();

            var result = await controller.Manage("Pending");

            var model = Assert.IsAssignableFrom<List<AdoptionRequest>>(Assert.IsType<ViewResult>(result).Model);
            Assert.Equal(2, model.Count);
            Assert.All(model, r => Assert.Equal("Pending", r.Status));
            Assert.Equal(2, (int)controller.ViewBag.PendingCount);
        }

        [Fact]
        public void ManagerActions_RequireManagerOrAdministratorRole()
        {
            foreach (var name in new[] { nameof(AdoptionRequestsController.Manage), nameof(AdoptionRequestsController.UpdateStatus) })
            {
                var authorize = typeof(AdoptionRequestsController).GetMethod(name)!
                    .GetCustomAttributes(typeof(AuthorizeAttribute), false)
                    .Cast<AuthorizeAttribute>().Single();

                Assert.Contains("Manager", authorize.Roles);
                Assert.Contains("Administrator", authorize.Roles);
            }
        }
    }
}
