using TeamProject.Domain.ValueObjects.Period;

namespace TeamProject.Tests.ValueObjects
{
    public class EduYearTests
    {
        [Fact]
        public void ConstructorTest()
        {
            _ = new EduYear(2020); // DoesNotThrow

            Assert.Throws<ArgumentException>(() =>
            {
                _ = new EduYear(-5);
            });

            var nowYear = DateTime.Now.Year;
            var wrongYear = nowYear + 2;

            Assert.Throws<ArgumentException>(() =>
            {
                _ = new EduYear(wrongYear);
            });
        }

        [Fact]
        public void EqualityTest()
        {
            var year1 = 2020;
            var year2 = 2021;

            EduYear eduYear1 = new(year1);
            EduYear eduYear2 = new(year1);
            EduYear eduYear3 = new(year2);
            EduYear? eduYearNull = null;


            Assert.Equal(eduYear1, eduYear2);
            Assert.NotEqual(eduYear1, eduYear3);
            Assert.NotEqual(eduYear1, eduYearNull);
        }
    }
}