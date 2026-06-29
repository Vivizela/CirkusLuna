namespace CirkusLuna.Logic
{
    public class Program
    {

        // This is a static property to store the currently logged-in user. It can be accessed from anywhere in the application.
        public static User LoggedInUser { get; set; } = null;
        public static void Main(string[] args)
        {
            NewClass newClass = new NewClass("Biggo");
            newClass.NewMethod();

            Animal george = new Giraffe();
            george.Eat();

            DictionaryClass dictionary = new DictionaryClass();
            dictionary.DictionaryAdd("11111111", "John", "Johnson");
            dictionary.DictionaryAdd("22222222", "John", "Jensen");
            dictionary.DictionaryAdd("33333333", "Jane", "Jensen");
            dictionary.DictionaryAdd("44444444", "Stinna", "Stinson");
            dictionary.FindPerson();
            dictionary.FilterFirstName();


            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddRazorPages(ConfigureRazorPagesOptions);

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                app.UseHsts();
            }

            app.UseHttpsRedirection();

            app.UseStaticFiles();

            app.UseRouting();

            app.UseAuthorization();

            app.MapRazorPages();

            app.Run();



        }

        private static void ConfigureRazorPagesOptions(Microsoft.AspNetCore.Mvc.RazorPages.RazorPagesOptions options)
        {
            options.RootDirectory = "/UserInterface/Pages";
        }
    }
}
