using Microsoft.VisualStudio.TestTools.UnitTesting;
using KaluginCalculator.Logic;
using System;

namespace KaluginCalculator.Tests
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator _calculator = null!;

        [TestInitialize]
        public void Setup()
        {
            _calculator = new Calculator();
        }

        [TestMethod]
        public void Add_PositiveNumbers_ReturnsCorrectSum()
        {
            double result = _calculator.Add(12.5, 7.5);
            Assert.AreEqual(20.0, result, 0.0001);
        }

        [TestMethod]
        public void Subtract_Numbers_ReturnsCorrectDifference()
        {
            double result = _calculator.Subtract(10, 15);
            Assert.AreEqual(-5, result, 0.0001);
        }

        [TestMethod]
        public void Multiply_Numbers_ReturnsCorrectProduct()
        {
            double result = _calculator.Multiply(4.5, 2);
            Assert.AreEqual(9.0, result, 0.0001);
        }

        [TestMethod]
        public void Divide_ValidNumbers_ReturnsCorrectQuotient()
        {
            double result = _calculator.Divide(15, 3);
            Assert.AreEqual(5, result, 0.0001);
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            Assert.ThrowsException<DivideByZeroException>(() => _calculator.Divide(10, 0));
        }

        [TestMethod]
        public void Power_PositiveExponent_ReturnsCorrectPower()
        {
            double result = _calculator.Power(2, 5);
            Assert.AreEqual(32, result, 0.0001);
        }

        [TestMethod]
        public void Power_ZeroExponent_ReturnsOne()
        {
            double result = _calculator.Power(7, 0);
            Assert.AreEqual(1, result, 0.0001);
        }
    }
}
