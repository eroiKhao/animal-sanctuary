using System.Security.Claims;
using AnimalSanctuary.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using Moq;

namespace AnimalSanctuary.Tests.Helpers
{

    public static class TestHelpers
    {
        public static ApplicationDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new ApplicationDbContext(options);
        }

        public static Mock<UserManager<ApplicationUser>> CreateUserManagerMock(string? userId)
        {
            var store = new Mock<IUserStore<ApplicationUser>>();
            var mock = new Mock<UserManager<ApplicationUser>>(
                store.Object, null!, null!, null!, null!, null!, null!, null!, null!);

            mock.Setup(m => m.GetUserId(It.IsAny<ClaimsPrincipal>())).Returns(userId);
            return mock;
        }

        public static void SetupController(Controller controller, string userId = "user-1", params string[] roles)
        {
            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, userId),
                new(ClaimTypes.Name, userId)
            };
            claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

            var httpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"))
            };

            controller.ControllerContext = new ControllerContext { HttpContext = httpContext };
            controller.TempData = new TempDataDictionary(httpContext, Mock.Of<ITempDataProvider>());
        }

        public static Species MakeSpecies(int id = 1, string uk = "Собака", string en = "Dog") =>
            new() { Id = id, NameUk = uk, NameEn = en };

        public static Animal MakeAnimal(int id = 1, string status = "Available", int speciesId = 1) =>
            new()
            {
                Id = id,
                NameUk = "Рекс",
                NameEn = "Rex",
                SpeciesId = speciesId,
                AgeMonths = 24,
                Gender = "Male",
                HealthStatus = "Healthy",
                Status = status,
                DescriptionUk = "Дружній і активний пес.",
                DescriptionEn = "Friendly and active dog.",
                CreatedAt = DateTime.Now
            };

        public static AdoptionRequest MakeRequest(int id = 1, int animalId = 1, string userId = "user-1",
            string type = "Adoption", string status = "Pending") =>
            new()
            {
                Id = id,
                AnimalId = animalId,
                UserId = userId,
                RequestType = type,
                Status = status,
                PhoneNumber = "+380501234567",
                HousingType = "House",
                PreferredVisitDate = DateTime.Today.AddDays(3),
                CreatedAt = DateTime.Now
            };
    }

    public class FakeLocalizer : IStringLocalizer<SharedResource>
    {
        public LocalizedString this[string name] => new(name, name);

        public LocalizedString this[string name, params object[] arguments] =>
            new(name, string.Format(name, arguments));

        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
            Enumerable.Empty<LocalizedString>();
    }

    public sealed class CultureScope : IDisposable
    {
        private readonly System.Globalization.CultureInfo _previous;

        public CultureScope(string culture)
        {
            _previous = System.Globalization.CultureInfo.CurrentUICulture;
            System.Globalization.CultureInfo.CurrentUICulture = new System.Globalization.CultureInfo(culture);
        }

        public void Dispose() => System.Globalization.CultureInfo.CurrentUICulture = _previous;
    }
}
