using AssetTrackingPrototype.Validation;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AssetTrackingPrototype.Tests
{
    [TestClass]
    public class SeverityTests
    {
        [TestMethod]
        public void SampleReport_IncludesOnlyHighAndCriticalLabels()
        {
            Assert.IsTrue(SeverityValidator.IsReportableSeverity("High"));
            Assert.IsTrue(SeverityValidator.IsReportableSeverity("CRITICAL"));
            Assert.IsFalse(SeverityValidator.IsReportableSeverity("Medium"));
            Assert.IsFalse(SeverityValidator.IsReportableSeverity(null));
        }
    }
}
