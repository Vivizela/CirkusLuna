namespace CirkusLuna.Logic
{
    public class Blog
    {

        public string Title { get; set; } = "";

        public string Content { get; set; } = "";

        public string Author { get; set; } = "";

        public Blog(string title, string content, string author)
        {
            Title = title;
            Content = content;
            Author = author;
        }
    }
}

