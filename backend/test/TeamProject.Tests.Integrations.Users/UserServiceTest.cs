using Microsoft.Extensions.DependencyInjection;
using TeamProject.Integrations.Users.Contract;

namespace TeamProject.Tests.Integrations.Users
{
    [Trait("Category", "Integration")]
    public class UserServiceTest(UserServiceTestFixture userServiceTestFixture) : IClassFixture<UserServiceTestFixture>
    {
        private readonly IServiceProvider serviceProvider = userServiceTestFixture.ServiceProvider;
        //private readonly InProcessTestCluster cluster = userServiceTestFixture.Cluster;

        private readonly string testUserId = "V.V.Testukhin";
        private readonly string testUserStudentId = "studen195e3pg0000p3nr85tl1234567";
        private readonly Guid testUserPersonId = Guid.Parse("9c519b15-6047-4345-b9f9-79bac185bcbe");
        private readonly string testUserPersonName = "Тестухин Василий Васильевич";

        [Fact]
        public async Task GetInfoByUsernameTest()
        {
            var userService = serviceProvider.GetRequiredService<IUserService>();

            var result = await userService.GetUserByIdAsync(testUserId, TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Equal(testUserPersonName, result.PersonName);
            Assert.Equal(testUserPersonId, result.PersonId);
        }

        [Fact]
        public async Task GetInfoByStudentIdTest()
        {
            var userService = serviceProvider.GetRequiredService<IUserService>();

            var result = await userService.GetUserByStudentIdAsync(testUserStudentId, TestContext.Current.CancellationToken);

            Assert.NotNull(result);
            Assert.Equal(testUserPersonName, result.PersonName);
            Assert.Equal(testUserPersonId, result.PersonId);
        }
    }
}