using System;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Security;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace AssetTrackingPrototype.Tests
{
    [TestClass, DoNotParallelize]
    public class SecurityTests
    {
        // SessionManager is static. Each test must begin and end signed out.
        [TestInitialize]
        public void BeforeEach() => SessionManager.EndSession();

        [TestCleanup]
        public void AfterEach() => SessionManager.EndSession();

        private static UserSession SignInAs(string department)
        {
            var user = new UserAccount
            {
                UserAccountID = 1, EmployeeID = 2, IsActive = true,
                DepartmentName = department
            };
            var session = new UserSession(user);
            SessionManager.StartSession(session);
            return session;
        }

        [TestMethod]
        public void AdministratorGuard_AllowsIT()
        {
            var session = SignInAs("Information Technology");
            Assert.AreSame(session, AuthorisationService.RequireAdministrator());
        }

        [TestMethod]
        public void AdministratorGuard_RejectsOperations()
        {
            SignInAs("Operations");
            Assert.ThrowsException<UnauthorizedAccessException>(
                () => { AuthorisationService.RequireAdministrator(); });
        }

        [TestMethod]
        public void Logout_ClearsTheSessionAndBlocksFurtherAccess()
        {
            SignInAs("Information Technology");
            SessionManager.EndSession();
            Assert.IsNull(SessionManager.CurrentUser);
            Assert.IsNull(SessionManager.LoginTime);
            Assert.ThrowsException<UnauthorizedAccessException>(
                () => { AuthorisationService.RequireAuthenticatedUser(); });
        }

        [TestMethod]
        public void PasswordHash_AcceptsOriginalAndRejectsDifferentInput()
        {
            string example = Guid.NewGuid().ToString("N");
            string hash = PasswordService.HashPassword(example);
            Assert.IsTrue(PasswordService.VerifyPassword(example, hash));
            Assert.IsFalse(PasswordService.VerifyPassword(example + "x", hash));
        }
    }
}
