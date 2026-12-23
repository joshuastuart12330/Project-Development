using System;

namespace AssetTrackingPrototype.Security
{
    public static class SessionManager
    {
        public static UserSession CurrentUser
        {
            get;
            private set;
        }

        public static DateTime? LoginTime
        {
            get;
            private set;
        }

        public static bool IsAuthenticated
        {
            get
            {
                return CurrentUser != null;
            }
        }

        // Establish an authenticated user session
        internal static void StartSession(UserSession session)
        {
            if (session == null)
            {
                throw new ArgumentNullException(
                    nameof(session));
            }

            if (IsAuthenticated)
            {
                throw new InvalidOperationException(
                    "A user session is already active.");
            }

            CurrentUser = session;

            LoginTime = DateTime.UtcNow;
        }

        // Remove authenticated session information
        public static void EndSession()
        {
            CurrentUser = null;

            LoginTime = null;
        }
    }
}