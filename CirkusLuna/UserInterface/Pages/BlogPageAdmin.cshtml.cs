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

        //This method is called when the form is submitted to create a new blog post.
        //It takes the title and content from the form, adds the blog post to the repository, and then redirects back to the page to show the updated list of blogs.
        //It sets the author of the blog post to the name of the currently logged-in user.
        public IActionResult OnPostCreateBlog()
        {
            RepositoryBlogs.AddBlog(Title, Content, Program.LoggedInUser.Name);
            return RedirectToPage();
        }

        public IActionResult OnPostDeleteBlog(string title)
        {
            RepositoryBlogs.DeleteBlog(title);
            return RedirectToPage();
        }
    }
}
