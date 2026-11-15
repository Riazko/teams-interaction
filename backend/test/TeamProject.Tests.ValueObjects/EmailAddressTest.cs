using TeamProject.Domain.ValueObjects.Shared;

namespace TeamProject.Tests.ValueObjects
{
    public class EmailAddressTest
    {
        [Fact]
        public void ConstructorTest()
        {
            _ = EmailAddress.From("test@test.org"); // DoesNotThrow

            Assert.Throws<ArgumentException>(() =>
            {
                _ = EmailAddress.From("test");
            });
        }

        [Fact]
        public void EqualityTest()
        {
            var value1 = "test1@test.org";
            var value2 = "test2@test.org";

            EmailAddress x1 = EmailAddress.From(value1);
            EmailAddress x2 = EmailAddress.From(value1);
            EmailAddress x3 = EmailAddress.From(value2);
            EmailAddress? x4 = null;


            Assert.Equal(x1, x2);
            Assert.NotEqual(x1, x3);
            Assert.NotEqual(x1, x4);
        }
    }
}
