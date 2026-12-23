using System;
using AssetTrackingPrototype.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AssetTrackingPrototype.Tests
{
    [TestClass]
    public class HardwareTests
    {
        [TestMethod]
        public void PurchaseDate_AllowsUnknownAndTodayButRejectsTomorrow()
        {
            Assert.IsTrue(HardwareValidator.IsValidPurchaseDate(null));
            Assert.IsTrue(HardwareValidator.IsValidPurchaseDate(DateTime.Today));
            Assert.IsFalse(HardwareValidator.IsValidPurchaseDate(DateTime.Today.AddDays(1)));
        }
    }
}
