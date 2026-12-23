using System;
using System.Threading.Tasks;
using AssetTrackingPrototype.Models;
using AssetTrackingPrototype.Repositories;
using AssetTrackingPrototype.Security;

namespace AssetTrackingPrototype.Services
{
    public class AuthenticationService
    {
        private readonly AuthenticationRepository
            authenticationRepository =
                new AuthenticationRepository();

        // Authenticate an employee using their email and password
        public async Task<UserSession> LoginAsync(
            string emailAddress,
            string password)
        {
            if (string.IsNullOrWhiteSpace(emailAddress) ||
                string.IsNullOrEmpty(password))
            {
                return null;
            }

            emailAddress = emailAddress.Trim();

            if (emailAddress.Length > 254 ||
                password.Length > 128)
            {
                return null;
            }

            UserAccount account =
                await authenticationRepository
                    .GetAccountByEmailAsync(emailAddress);

            if (account == null)
                return null;

            bool validPassword = await Task.Run(
                () => PasswordService.VerifyPassword(
                    password,
                    account.PasswordHash));

            if (!validPassword || !account.IsActive)
                return null;

            return new UserSession(account);
        }
    }
}