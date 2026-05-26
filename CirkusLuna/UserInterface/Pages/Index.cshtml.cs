using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Security.Cryptography.X509Certificates;

namespace CirkusLuna.UserInterface.Pages
{
    public class IndexModel : PageModel
    {
        private bool _usersPopulated = false;
        public void OnGet()
        {
            if (_usersPopulated == false)
            {
                PopulateUsers();
            }
        }
        public void PopulateUsers()
        {
            Data.RepositoryUsers.AddUser("John Johnson", "john@johnsnon.com", "123456", false);
            Data.RepositoryUsers.AddUser("John Adminson", "john@adminson.com", "123456", true);
            _usersPopulated = true;
        }
        public void OnPostUser()
        {
            Logic.Program.LoggedInUser = Data.RepositoryUsers.GetUser("john@johnsnon.com");
            if (Program.LoggedInUser.IsAdmin == true)
            {
                Console.WriteLine("Admin");
            }
            else
            {
                Console.WriteLine("Not Admin");
            }
        }

        public void OnPostAdmin()
        {
            Logic.Program.LoggedInUser = Data.RepositoryUsers.GetUser("john@adminson.com");
            if (Program.LoggedInUser.IsAdmin == true)
            {
                Console.WriteLine("Admin");
            }
            else
            {
                Console.WriteLine("Not Admin");
            }

        }
    }
}
