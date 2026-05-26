using CirkusLuna.Logic;

namespace CirkusLuna.Data
{
    public class RepositoryBlogs
    {

        private static List<Blog> blogs = new List<Blog>();

        public static List<Blog> GetAllBlogs()
        {
            return blogs;
        }

        public static bool AddBlog(string title, string content, string author)
        {
            foreach (Logic.Blog blog in blogs)
            {
                if (blog.Title == title)
                {
                    return false;
                }
            }
            blogs.Add(new Logic.Blog(title, content, author));
            return true;
        }

        public static bool DeleteBlog(string title)
        {
            foreach (Logic.Blog blog in blogs)
            {
                if (blog.Title == title)
                {
                    blogs.Remove(blog);
                    return true;
                }
            }
            return false;
        }
    }
}
