using System.Security.Cryptography;
using System.Text;

namespace IoTmate.DeviceSimulator.Services
{
    public static class DeviceCredentialProtector
    {
        private const string ProtectedValuePrefix = "dpapi:";

        public static string Protect(string value)
        {
            ArgumentNullException.ThrowIfNull(value);
            var bytes = Encoding.UTF8.GetBytes(value);
            var protectedBytes = ProtectedData.Protect(bytes, null, DataProtectionScope.CurrentUser);
            return ProtectedValuePrefix + Convert.ToBase64String(protectedBytes);
        }

        public static string ProtectIfNeeded(string value)
        {
            return string.IsNullOrEmpty(value)
                || value.StartsWith(ProtectedValuePrefix, StringComparison.Ordinal)
                ? value
                : Protect(value);
        }

        public static string UnprotectOrLegacy(string value)
        {
            ArgumentNullException.ThrowIfNull(value);
            if (!value.StartsWith(ProtectedValuePrefix, StringComparison.Ordinal))
            {
                return value;
            }

            var protectedBytes = Convert.FromBase64String(value[ProtectedValuePrefix.Length..]);
            var bytes = ProtectedData.Unprotect(protectedBytes, null, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(bytes);
        }
    }
}
