using System;
using System.Collections.Generic;

namespace cinema
{
    public static class AuthService
    {
        private static Dictionary<string, string> users =
            new Dictionary<string, string>(
                StringComparer.OrdinalIgnoreCase)
            {
                { "admin", "12345" },
                { "cashier", "12345" }
            };

        public static bool Authenticate(
            string login, string password, out string role)
        {
            role = "";

            if (users.ContainsKey(login) &&
                users[login] == password)
            {
                role = login == "admin"
                    ? "Администратор"
                    : "Кассир";

                return true;
            }

            return false;
        }

        public static bool ResetPassword(
            string login, string newPassword)
        {
            if (!users.ContainsKey(login))
                return false;

            users[login] = newPassword;
            return true;
        }
    }
}