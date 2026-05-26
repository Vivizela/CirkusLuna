using CirkusLuna.Data;
using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CirkusLuna.UserInterface.Pages
{
    public class BlogPageAdminModel : PageModel
    {
        [BindProperty]
        public string Title { get; set; } = "";

        [BindProperty]
        public string Content { get; set; } = "";

        public List<Blog> Blogs { get; set; }

        public void OnGet()
        {
            Blogs = RepositoryBlogs.GetAllBlogs();
        }

        public IActionResult OnPostCreateBlog()
        {
            RepositoryBlogs.AddBlog(Title, Content, Logic.Program.LoggedInUser.Name);
            return RedirectToPage();
        }
        public IActionResult OnPostDeleteBlog(string title)
        {
            RepositoryBlogs.DeleteBlog(title);
            return RedirectToPage();
        }
    }
}
