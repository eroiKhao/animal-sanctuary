using AnimalSanctuary.Controllers;
using AnimalSanctuary.Models;
using AnimalSanctuary.Tests.Helpers;
using Microsoft.AspNetCore.Mvc;

namespace AnimalSanctuary.Tests.Controllers
{
    public class FavoritesControllerTests
    {
        private static (FavoritesController controller, ApplicationDbContext context) CreateSut(string userId = "user-1")
        {
            var context = TestHelpers.CreateContext();
            var controller = new FavoritesController(context, TestHelpers.CreateUserManagerMock(userId).Object);
            TestHelpers.SetupController(controller, userId);
            return (controller, context);
        }

        [Fact]
        public async Task Toggle_AddsFavoriteFirst_ThenRemovesIt()
        {
            var (controller, context) = CreateSut();

            await controller.Toggle(5);
            Assert.Single(context.Favorites);
            Assert.Equal("user-1", context.Favorites.Single().UserId);

            await controller.Toggle(5);
            Assert.Empty(context.Favorites);
        }

        [Fact]
        public async Task Index_ReturnsOnlyCurrentUsersFavorites_NewestFirst()
        {
            var (controller, context) = CreateSut("user-1");
            context.Species.Add(TestHelpers.MakeSpecies());
            context.Animals.AddRange(TestHelpers.MakeAnimal(1), TestHelpers.MakeAnimal(2), TestHelpers.MakeAnimal(3));
            context.Favorites.AddRange(
                new Favorite { UserId = "user-1", AnimalId = 1, AddedAt = DateTime.Now.AddDays(-1) },
                new Favorite { UserId = "user-1", AnimalId = 2, AddedAt = DateTime.Now },
                new Favorite { UserId = "user-2", AnimalId = 3, AddedAt = DateTime.Now });
            await context.SaveChangesAsync();

            var result = await controller.Index();

            var model = Assert.IsAssignableFrom<List<Favorite>>(Assert.IsType<ViewResult>(result).Model);
            Assert.Equal(new[] { 2, 1 }, model.Select(f => f.AnimalId).ToArray());
        }
    }
}
