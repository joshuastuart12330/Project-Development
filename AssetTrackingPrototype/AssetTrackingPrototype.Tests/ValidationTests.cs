using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AssetTrackingPrototype.Tests
{
    [TestClass]
    public class ValidationTests
    {
        [TestMethod]
        public void Email_AcceptsAddressAndRejectsMissingAtSign()
        {
            Assert.IsTrue(EmployeeValidator.IsValidEmail("alex@example.com"));
            Assert.IsFalse(EmployeeValidator.IsValidEmail("alex.example.com"));
        }

        [TestMethod]
        public void Password_EnforcesBothLengthBoundaries()
        {
            Assert.IsFalse(PasswordValidator.IsValidPassword(new string('a', 14)));
            Assert.IsTrue(PasswordValidator.IsValidPassword(new string('a', 15)));
            Assert.IsTrue(PasswordValidator.IsValidPassword(new string('a', 128)));
            Assert.IsFalse(PasswordValidator.IsValidPassword(new string('a', 129)));
        }

        [TestMethod]
        public void Software_RequiresAnEmployeeSelection()
        {
            Assert.IsFalse(SoftwareValidator.IsValidEmployee(0));
            Assert.IsTrue(SoftwareValidator.IsValidEmployee(1));
        }

        [TestMethod]
        public void EmployeeDependencies_RecognisesEachKindOfLink()
        {
            Assert.IsFalse(new EmployeeDependencies().HasDependencies);
            Assert.IsTrue(new EmployeeDependencies { HardwareCount = 1 }.HasDependencies);
            Assert.IsTrue(new EmployeeDependencies { SoftwareCount = 1 }.HasDependencies);
            Assert.IsTrue(new EmployeeDependencies { AccountCount = 1 }.HasDependencies);
        }
    }
}
