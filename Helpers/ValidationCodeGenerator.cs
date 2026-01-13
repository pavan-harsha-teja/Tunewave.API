using System;
using System.Linq;

namespace Tunewave.API.Helpers
{
    public static class ValidationCodeGenerator
    {
        private static readonly char[] Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ".ToCharArray();
        private static readonly char[] Lowercase = "abcdefghijklmnopqrstuvwxyz".ToCharArray();
        private static readonly char[] Digits = "0123456789".ToCharArray();

        private static readonly char[] AllChars =
            Uppercase.Concat(Lowercase).Concat(Digits).ToArray();

        public static string Generate(int length)
        {
            if (length < 3)
                throw new ArgumentException("Length must be at least 3.");

            var random = new Random();

            // 🔒 Ensure mandatory characters
            var result = new char[length];
            result[0] = Uppercase[random.Next(Uppercase.Length)];
            result[1] = Lowercase[random.Next(Lowercase.Length)];
            result[2] = Digits[random.Next(Digits.Length)];

            // 🔀 Fill remaining characters randomly
            for (int i = 3; i < length; i++)
            {
                result[i] = AllChars[random.Next(AllChars.Length)];
            }

            // 🔄 Shuffle result
            return new string(result.OrderBy(_ => random.Next()).ToArray());
        }
    }
}
