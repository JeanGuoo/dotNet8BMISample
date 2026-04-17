using Microsoft.VisualStudio.TestTools.UnitTesting;
using HealthMgr;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HealthMgr.Tests
{
    [TestClass()]
    public class BmiCalculatorTests
    {
        [TestMethod()]
        public void CalculateTest()
        {
            HealthMgr.BmiCalculator bmi = new HealthMgr.BmiCalculator();
            bmi.Height = 170;
            bmi.Weight = 70;

            var result = bmi.Calculate();

            Assert.AreEqual("24.22", result.ToString("00.00"));
        }

        [TestMethod()]
        public void Calculate_WithParameters_ReturnsExpectedValue()
        {
            HealthMgr.BmiCalculator bmi = new HealthMgr.BmiCalculator();

            var result = bmi.Calculate(70, 170);

            Assert.AreEqual("24.22", result.ToString("00.00"));
        }

        [TestMethod()]
        public void Calculate_WithInvalidWeight_ThrowsArgumentOutOfRangeException()
        {
            HealthMgr.BmiCalculator bmi = new HealthMgr.BmiCalculator();

            var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() => bmi.Calculate(0, 170));

            Assert.AreEqual("weight", ex.ParamName);
        }

        [TestMethod()]
        public void Calculate_WithInvalidHeight_ThrowsArgumentOutOfRangeException()
        {
            HealthMgr.BmiCalculator bmi = new HealthMgr.BmiCalculator();

            var ex = Assert.ThrowsException<ArgumentOutOfRangeException>(() => bmi.Calculate(70, 0));

            Assert.AreEqual("height", ex.ParamName);
        }
    }
}