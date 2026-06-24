using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace CanticleWEB.Application.Common
{

    public static class Util 
    {
        

    
        /* ================================
         * STRING HELPERS
         * ================================ */
        public static bool IsNullOrEmpty(string? value)
            => string.IsNullOrWhiteSpace(value);

        public static string SafeTrim(string? value)
            => value?.Trim() ?? string.Empty;

        public static string ToUpperSafe(string? value)
            => SafeTrim(value).ToUpperInvariant();

        public static string ToLowerSafe(string? value)
            => SafeTrim(value).ToLowerInvariant();

        /* ================================
         * DATE & TIME HELPERS
         * ================================ */

        public static DateTime UtcNow()
            => DateTime.UtcNow;

        public static string ToSqlDate(DateTime date)
            => date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        public static string ToSqlDateTime(DateTime date)
            => date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);

        public static DateTime StartOfDay(DateTime date)
            => date.Date;

        public static DateTime EndOfDay(DateTime date)
            => date.Date.AddDays(1).AddTicks(-1);

        public static bool IsExpired(DateTime expiry)
            => expiry <= DateTime.UtcNow;

        /* ================================
         * NUMBER / SAFE CONVERSION
         * ================================ */

        public static int ToInt(string? value, int defaultValue = 0)
            => int.TryParse(value, out var result) ? result : defaultValue;

        public static decimal ToDecimal(string? value, decimal defaultValue = 0)
            => decimal.TryParse(value, out var result) ? result : defaultValue;

        /* ================================
         * SECURITY / HASHING
         * ================================ */

        /// <summary>
        /// SHA256 hash (not recommended for passwords).
        /// </summary>
        public static string Sha256(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            return Convert.ToHexString(bytes);
        }

        /// <summary>
        /// Secure password hash using PBKDF2.
        /// </summary>
        public static string HashPassword(string password)
        {
            using var deriveBytes = new Rfc2898DeriveBytes(
                password,
                16,
                10000,
                HashAlgorithmName.SHA256);

            var salt = deriveBytes.Salt;
            var key = deriveBytes.GetBytes(32);

            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

      

        /* ================================
         * GUARD / VALIDATION
         * ================================ */

        public static void GuardNotNull(object? value, string name)
        {
            if (value is null)
                throw new ArgumentNullException(name);
        }

        public static void GuardNotNullOrEmpty(string? value, string name)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"{name} cannot be null or empty");
        }

        /* ================================
         * PAGINATION
         * ================================ */

        public static int NormalizePageNumber(int pageNumber)
            => pageNumber <= 0 ? 1 : pageNumber;

        public static int NormalizePageSize(int pageSize, int maxPageSize = 100)
            => pageSize <= 0 ? 10 : Math.Min(pageSize, maxPageSize);

        /* ================================
         * COLLECTION HELPERS
         * ================================ */

        public static bool HasAny<T>(IEnumerable<T>? source)
            => source != null && System.Linq.Enumerable.Any(source);

        /* ================================
         * GENERAL HELPERS
         * ================================ */

        public static Guid NewGuid()
            => Guid.NewGuid();


        public static string EncryptPword(string icText)
        {
            int icLen;
            string icNewText = string.Empty;
            char icChar;
            icLen = icText.Length;
            for (int i = 1; (i <= icLen); i++)
            {
                icChar = Convert.ToChar(icText.Substring((i - 1), 1));
                if (icChar >= 65 && icChar <= 90)
                    icChar = ((char)((int)icChar + 127));
                if (icChar >= 97 && icChar <= 122)
                    icChar = ((char)((int)icChar + 121));
                if (icChar >= 48 && icChar <= 57)
                    icChar = ((char)((int)icChar + 196));
                if (icChar == 32)
                    icChar = ' ';
                icNewText = (icNewText + icChar);
            }
            return icNewText;
        }
        public static string Decrypt(string icText)
        {
            int icLen;
            string icNewText = string.Empty;
            char icChar;
            icLen = icText.Length;
            for (int i = 1; (i <= icLen); i++)
            {
                icChar = Convert.ToChar(icText.Substring((i - 1), 1));

                if (icChar >= 192 && icChar <= 217)
                    icChar = ((char)((int)icChar - 127));
                if (icChar >= 218 && icChar <= 242)
                    icChar = ((char)((int)icChar - 121));
                if (icChar >= 244 && icChar <= 253)
                    icChar = ((char)((int)icChar - 196));
                if (icChar == 32)
                    icChar = ' ';
                icNewText = (icNewText + icChar);
            }
            return icNewText;
        }

       

    }
}
