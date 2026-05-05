using Xunit;
using ClassLibrary1; // если в библиотеке namespace LabWork

namespace ConverterTests
{
    public class ConverterTests
    {
        [Fact]
        public void Do_XGreaterThan100_Returns1000()
        {
            Assert.Equal(1000, Converter.Do(100.1f));
            Assert.Equal(1000, Converter.Do(150f));
        }

        [Fact]
        public void Do_XBetween0And100_ReturnsIntegerPart()
        {
            Assert.Equal(100, Converter.Do(100.0f)); // граница
            Assert.Equal(50, Converter.Do(50.7f));
            Assert.Equal(0, Converter.Do(0.0f));
        }

        [Fact]
        public void Do_XBetweenMinus50And0_ThrowsArgumentException()
        {
            Assert.Throws<ArgumentException>(() => Converter.Do(-0.1f));
            Assert.Throws<ArgumentException>(() => Converter.Do(-50.0f));
        }

        [Fact]
        public void Do_XBetweenMinus100AndMinus50_ReturnsIntegerPartMinus5()
        {
            Assert.Equal(-55, Converter.Do(-50.1f)); // -50.1f -> (int)(-50) -5 = -55
            Assert.Equal(-80, Converter.Do(-75.3f));
            Assert.Equal(-105, Converter.Do(-100.0f));
        }

        [Fact]
        public void Do_XLessThanMinus100_ReturnsMinus2000()
        {
            Assert.Equal(-2000, Converter.Do(-100.1f));
            Assert.Equal(-2000, Converter.Do(-200f));
        }

        [Fact]
        public void Do_NegativeZero_ReturnsZero()
        {
            // -0.0f == 0.0f, попадает в диапазон [0;100]
            Assert.Equal(0, Converter.Do(-0.0f));
        }
    }
}