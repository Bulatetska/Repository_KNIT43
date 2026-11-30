using FiguresHierarchy;
using Xunit;

namespace lab9
{
    public class TriangleTests
    {
        [Fact]
        public void Constructor_ValidSides_SetsNameAndSides()
        {
            var triangle = new Triangle("ValidTriangle", 3, 4, 5);

            triangle.GetABC(out double a, out double b, out double c);

            Assert.Equal("ValidTriangle", triangle.Name);
            Assert.Equal(3, a);
            Assert.Equal(4, b);
            Assert.Equal(6, c);
        }

        [Fact]
        public void Constructor_InvalidSides_SetsDefaultSides()
        {
            var triangle = new Triangle("Invalid", 1, 2, 10);

            triangle.GetABC(out double a, out double b, out double c);

            Assert.Equal(1, a);
            Assert.Equal(1, b);
            Assert.Equal(1, c);
        }

        [Fact]
        public void SetABC_ValidSides_UpdatesSides()
        {
            var triangle = new Triangle("T", 1, 1, 1);

            triangle.SetABC(5, 6, 7);
            triangle.GetABC(out double a, out double b, out double c);

            Assert.Equal(5, a);
            Assert.Equal(6, b);
            Assert.Equal(7, c);
        }

        [Fact]
        public void SetABC_InvalidSides_ResetsToDefault()
        {
            var triangle = new Triangle("T", 3, 4, 5);

            triangle.SetABC(1, 2, 3);
            triangle.GetABC(out double a, out double b, out double c);

            Assert.Equal(1, a);
            Assert.Equal(1, b);
            Assert.Equal(1, c);
        }

        [Fact]
        public void Area_ReturnsCorrectHeronArea()
        {
            var triangle = new Triangle("T", 3, 4, 5);

            double actual = triangle.Area();

            Assert.Equal(6.0, actual, precision: 6);
        }

        [Fact]
        public void Area2_ReturnsCorrectHeronArea()
        {
            var triangle = new Triangle("T", 3, 4, 5);

            double actual = triangle.Area2;

            Assert.Equal(6.0, actual, precision: 6);
        }
    }
}
