using NUnit.Framework;
using EmployeeManagerApp_2;
using System;
using EmployeeManagerApp_2.Models;

namespace EmployeeManagerApp_2.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
        {
            // 1. ARRANGE: SET UP THE INITIAL STATE
            var employee = new Employee { Salary = 60000m };
            decimal expectedBonus = 6000m;

            // 2. ACT: EXECUTE THE METHOD BEING TESTED
            decimal actualBonus = employee.CalculateAnnualBonus();

            // 3. ASSER: VERIFY THE RESULT MATCHES OUR EXPECTATION
            Assert.AreEqual(expectedBonus, actualBonus);
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
            // 1. ARRANGE
            var employee = new Employee { Salary = -5000m };

            // 2. ACT & 3. ASSERT
            // WE ASSERT THAT CALLING THIS METHOD WITH BAD DATA THROWS AN EXCEPTION
            Assert.Throws<ArgumentException>(() => employee.CalculateAnnualBonus());
        }
    }
}
