using CirkusLuna.Data;
using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CirkusLuna.UserInterface.Pages
{
    public class IndexModel : PageModel
    {
        private bool usersPopulated = false;
        public void OnGet()
        {
            if (usersPopulated == false)
            {
                PopulateUsers();
            }
        }

        // This method populates the user repository with two users, one regular user and one admin user.
        // It is called in the OnGet method to ensure that the users are only populated once when the page is first accessed.
        public void PopulateUsers()
        {
            RepositoryUsers.AddUser("John Johnson", "john@johnsnon.com", "123456", false);
            RepositoryUsers.AddUser("John Adminson", "john@adminson.com", "123456", true);
            usersPopulated = true;
        }

        public void OnPostUser()
        {
            Program.LoggedInUser = RepositoryUsers.GetUser("john@johnsnon.com");
        }


        public void OnPostAdmin()
        {
            Program.LoggedInUser = RepositoryUsers.GetUser("john@adminson.com");
        }
    }
}
