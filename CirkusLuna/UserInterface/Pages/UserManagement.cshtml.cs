using CirkusLuna.Data;
using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CirkusLuna.UserInterface.Pages
{
    public class UserManagementModel : PageModel
    {
        [BindProperty]
        public string Name { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public string Password { get; set; }

        [BindProperty]
        public bool IsAdmin { get; set; }

        [BindProperty]
        public string ArtistName { get; set; }

        [BindProperty]
        public string StageName { get; set; }

        [BindProperty]
        public string Job { get; set; }
        public List<User> Users { get; set; }
        public List<Artist> Artists { get; set; }

        public void OnGet()
        {
            Users = RepositoryUsers.GetAllUsers();
            Artists = RepositoryPerformances.GetAllArtists();
        }
        public IActionResult OnPostCreateUser()
        {
            bool success = RepositoryUsers.AddUser(Name, Email, Password, IsAdmin);
            foreach (var user in RepositoryUsers.GetAllUsers())
            {
                Console.WriteLine($"{user.Name} - {user.Email} - Admin: {user.IsAdmin}");
            }
            Console.WriteLine("Created User");
            Console.WriteLine(success);
            return RedirectToPage();
        }
        public IActionResult OnPostDeleteUser(string email)
        {
            RepositoryUsers.DeleteUser(email);

            return RedirectToPage();
        }
        public IActionResult OnPostCreateArtist()
        {
            bool success = RepositoryPerformances.AddArtist(ArtistName, StageName, Job);
            Console.WriteLine("Created Artist");
            return RedirectToPage();
        }

    }
}