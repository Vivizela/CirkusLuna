using CirkusLuna.Data;
using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CirkusLuna.UserInterface.Pages
{
    public class BlogPageModel : PageModel
    {
        public List<Blog> Blogs { get; set; }

        public void OnGet()
        {
            Blogs = RepositoryBlogs.GetAllBlogs();
        }
    }
}
