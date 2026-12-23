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

        public static bool IsAuthenticated
        {
            get
            {
                return CurrentUser != null;
            }
        }

        // Store the authenticated session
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
                    "A session is already active.");
            }

            CurrentUser = session;
        }

        // Remove the current session
        public static void EndSession()
        {
            CurrentUser = null;
        }
    }
}