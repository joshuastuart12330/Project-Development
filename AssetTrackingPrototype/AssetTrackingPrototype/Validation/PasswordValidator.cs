namespace AssetTrackingPrototype.Validation
{
    public static class PasswordValidator
    {
        public static bool IsValidPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                return false;

            if (password.Length < 15)
                return false;

            if (password.Length > 128)
                return false;

            return true;
        }
    }
}