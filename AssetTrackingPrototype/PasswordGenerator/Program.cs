using System;
using System.Text;
using Isopoh.Cryptography.Argon2;

namespace PasswordGenerator
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ScottishGlen Password Generator");
            Console.WriteLine();

            Console.Write("Enter password: ");

            string password = ReadPassword();

            if (string.IsNullOrWhiteSpace(password) ||
                password.Length < 15 ||
                password.Length > 128)
            {
                Console.WriteLine(
                    "Password must be between 15 and 128 characters.");

                Console.ReadKey();
                return;
            }

            Console.Write("Confirm password: ");

            string confirmation = ReadPassword();

            if (password != confirmation)
            {
                Console.WriteLine("Passwords do not match.");
                Console.ReadKey();
                return;
            }

            string hash = Argon2.Hash(
                password,
                timeCost: 3,
                memoryCost: 65536,
                parallelism: 1,
                type: Argon2Type.HybridAddressing,
                hashLength: 32);

            Console.WriteLine();
            Console.WriteLine("Generated password hash:");
            Console.WriteLine();
            Console.WriteLine(hash);
            Console.WriteLine();
            Console.WriteLine("Press any key to exit.");

            Console.ReadKey(true);
        }

        private static string ReadPassword()
        {
            StringBuilder password = new StringBuilder();

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Enter)
                    break;

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password.Length--;
                        Console.Write("\b \b");
                    }
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password.Append(key.KeyChar);
                    Console.Write("*");
                }
            }

            Console.WriteLine();

            return password.ToString();
        }
    }
}