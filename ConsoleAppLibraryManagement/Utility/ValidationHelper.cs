using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ConsoleAppLibraryManagement.Utility
{
    public static class Validation
    {
        private static Random random = new Random();

        // Auto-generate unique 5-digit ISBN
        public static string GenerateISBN()
        {
            return string.Concat(Enumerable.Range(0, 5).Select(_ => random.Next(0, 10).ToString()));
        }

        // Validate Book Title and Author (Only letters, numbers, spaces)
        public static bool IsValidText(string input)
        {
            return Regex.IsMatch(input, @"^[a-zA-Z0-9\s]+$");
        }
    }
}