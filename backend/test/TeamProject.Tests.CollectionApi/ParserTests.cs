using TeamProject.Collections.Querying.Parsing;

namespace TeamProject.Tests.CollectionApi
{
    public class ParserTests
    {
        [Fact]
        public void TestSingleOperators()
        {
            var parser = new FilterParser();

            Assert.Equal("field == 42", FilterParser.Parse("field eq 42").ToString());
            Assert.Equal("field != 42", FilterParser.Parse("field ne 42").ToString());
            Assert.Equal("field > 42", FilterParser.Parse("field gt 42").ToString());
            Assert.Equal("field >= 42", FilterParser.Parse("field ge 42").ToString());
            Assert.Equal("field < 42", FilterParser.Parse("field lt 42").ToString());
            Assert.Equal("field <= 42", FilterParser.Parse("field le 42").ToString());
        }

        [Fact]
        public void TestSingleInOperator()
        {
            var parser = new FilterParser();

            Assert.Equal("field IN (42)", FilterParser.Parse("field in (42)").ToString());
            Assert.Equal("field IN ('active', 'completed')", FilterParser.Parse("field in ('active', 'completed')").ToString());
        }

        [Fact]
        public void TestNullValues()
        {
            var parser = new FilterParser();

            Assert.Equal("field == null", FilterParser.Parse("field eq null").ToString());
            Assert.Equal("field != null", FilterParser.Parse("field ne null").ToString());

            Assert.Throws<Exception>(() =>
            {
                _ = FilterParser.Parse("field gt null");
            });
            Assert.Throws<Exception>(() =>
            {
                _ = FilterParser.Parse("field ge null");
            });
            Assert.Throws<Exception>(() =>
            {
                _ = FilterParser.Parse("field lt null");
            });
            Assert.Throws<Exception>(() =>
            {
                _ = FilterParser.Parse("field le null");
            });
        }

        [Fact]
        public void TestLogicalOperations()
        {
            var parser = new FilterParser();

            var a1 = "(status eq 'active' or role eq 'admin') and price lt 1000";
            var e1 = "((status == 'active' OR role == 'admin') AND price < 1000)";

            Assert.Equal(e1, FilterParser.Parse(a1).ToString());

            var a2 = "(field1 ge 2 and field2 le 3) or (field1 ge 5 and field2 le 7) or (field1 ge 9 and field2 le 11) or field1 eq 15";
            var e2 = "((field1 >= 2 AND field2 <= 3) OR (field1 >= 5 AND field2 <= 7) OR (field1 >= 9 AND field2 <= 11) OR field1 == 15)";

            Assert.Equal(e2, FilterParser.Parse(a2).ToString());

            var a3 = "status in ('active', 'draft') and price lt 1000";
            var e3 = "(status IN ('active', 'draft') AND price < 1000)";

            Assert.Equal(e3, FilterParser.Parse(a3).ToString());
        }
    }
}