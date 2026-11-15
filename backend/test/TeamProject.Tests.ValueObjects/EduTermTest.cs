using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Tests.ValueObjects
{
    public class EduTermTest
    {
        [Fact]
        public void ConstructorTest()
        {
            _ = new EduTerm(1); // DoesNotThrow
            _ = new EduTerm(2); // DoesNotThrow

            Assert.Throws<ArgumentException>(() =>
            {
                _ = new EduTerm(3);
            });
            Assert.Throws<ArgumentException>(() =>
            {
                _ = new EduTerm(-1);
            });
        }

        [Fact]
        public void EqualityTest()
        {
            var term1 = 1;
            var term2 = 2;

            EduTerm eduTerm1 = new(term1);
            EduTerm eduTerm2 = new(term1);
            EduTerm eduTerm3 = new(term2);
            EduTerm? eduTermNull = null;


            Assert.Equal(eduTerm1, eduTerm2);
            Assert.NotEqual(eduTerm1, eduTerm3);
            Assert.NotEqual(eduTerm1, eduTermNull);
        }

        [Fact]
        public void PredefinedValuesTest()
        {
            EduTerm eduTerm1 = new(1);

            Assert.Equal(EduTerm.Autumn, eduTerm1);
            Assert.NotEqual(EduTerm.Spring, eduTerm1);

            EduTerm eduTerm2 = new(2);

            Assert.NotEqual(EduTerm.Autumn, eduTerm2);
            Assert.Equal(EduTerm.Spring, eduTerm2);
        }
    }
}
