using Microsoft.VisualStudio.TestTools.UnitTesting;
using CalculatorLibrary;
using System;

namespace CalculatorLibraryTests
{
    [TestClass]
    public class CalculatorTests
    {
        private Calculator calculator;

        [TestInitialize]
        public void Setup()
        {
            calculator = new Calculator();
        }

        [TestMethod]
        public void Add_TwoNumbers_ReturnsCorrectSum()
        {
            double result = calculator.Add(10, 5);

            Assert.AreEqual(15, result);
        }

        [TestMethod]
        public void Add_WithZero_ReturnsSameNumber()
        {
            double result = calculator.Add(10, 0);

            Assert.AreEqual(10, result);
        }

        [TestMethod]
        public void Subtract_TwoNumbers_ReturnsCorrectDifference()
        {
            double result = calculator.Subtract(10, 5);

            Assert.AreEqual(5, result);
        }

        [TestMethod]
        public void Subtract_Zero_ReturnsSameNumber()
        {
            double result = calculator.Subtract(10, 0);

            Assert.AreEqual(10, result);
        }

        [TestMethod]
        public void Multiply_TwoNumbers_ReturnsCorrectProduct()
        {
            double result = calculator.Multiply(10, 5);

            Assert.AreEqual(50, result);
        }

        [TestMethod]
        public void Multiply_ByZero_ReturnsZero()
        {
            double result = calculator.Multiply(10, 0);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Divide_TwoNumbers_ReturnsCorrectQuotient()
        {
            double result = calculator.Divide(10, 5);

            Assert.AreEqual(2, result);
        }

        [TestMethod]
        public void Divide_ByZero_ThrowsDivideByZeroException()
        {
            Assert.ThrowsException<DivideByZeroException>(() =>
            {
                calculator.Divide(10, 0);
            });
        }
    }
}