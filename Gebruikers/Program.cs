using Gebruikers.Models;
using Gebruikers.Services;

namespace Gebruikers
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Register");
            Console.WriteLine();
            Console.Write("Gebruikersnaam: ");
            string usernameRegister = Console.ReadLine();

            Console.Write("Wachtwoord: ");
            string passwordRegister = Console.ReadLine();

            UserManager manager = new UserManager();
            manager.Register(usernameRegister, passwordRegister);

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Registratie succesvol!");
            Console.ResetColor();
            Console.ReadLine();
            Console.Clear();

            Console.WriteLine("Login");
            Console.WriteLine();
            Console.Write("Gebruikersnaam: ");
            string usernameLogin = Console.ReadLine();

            Console.Write("Wachtwoord: ");
            string passwordLogin = Console.ReadLine();

            Login credentials = new Login();
            credentials.Username = usernameLogin;
            credentials.Password = passwordLogin;

        
            bool isSucces = manager.TryLogin(credentials);

            if (isSucces)
            {
                Console.WriteLine("Login succesvol");
            }
            else
            {
                Console.WriteLine("Login mislukt");
            }
        }
    }
}
