using CirkusLuna.Data;
using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CirkusLuna.UserInterface.Pages
{
    public class TicketPageAdminModel : PageModel
    {
        [BindProperty]
        public string Title { get; set; }

        [BindProperty]
        public string City { get; set; }

        [BindProperty]
        public DateTime PerformanceDate { get; set; }

        [BindProperty]
        public double AdultTicketPrice { get; set; }

        [BindProperty]
        public double ChildTicketPrice { get; set; }

        [BindProperty]
        public double VipTicketPrice { get; set; }

        [BindProperty]
        public string Description { get; set; }

        [BindProperty]
        public List<string> SelectedArtists { get; set; } = new List<string>();

        [BindProperty]
        public int EditId { get; set; }


        public List<Performance> Performances { get; set; }

        public List<Artist> Artists { get; set; }

        public void OnGet()
        {
            Performances = RepositoryPerformances.GetAllPerformances();

            Artists = RepositoryPerformances.GetAllArtists();

            PerformanceDate = DateTime.Today;
        }

        // This method is called when the form is submitted to save a performance.
        // It collects the selected artists, checks if it's an edit or a new performance, and then calls the appropriate repository method to save the data.
        public IActionResult OnPostSave()
        {
            List<Artist> selectedArtistObjects = new List<Artist>();

            List<Artist> allArtists = RepositoryPerformances.GetAllArtists();

            foreach (Artist artist in allArtists)
            {
                foreach (string selectedArtist in SelectedArtists)
                {
                    if (artist.StageName == selectedArtist)
                    {
                        selectedArtistObjects.Add(artist);
                    }
                }
            }
            if (EditId > 0)
            {
                RepositoryPerformances.UpdatePerformance(EditId, Title, City, PerformanceDate, selectedArtistObjects, AdultTicketPrice, ChildTicketPrice, VipTicketPrice, Description);
            }
            else
            {
                RepositoryPerformances.AddPerformance(Title, City, PerformanceDate, selectedArtistObjects, AdultTicketPrice, ChildTicketPrice, VipTicketPrice, Description);
            }
            return RedirectToPage();
        }

        public IActionResult OnPostDelete(int id)
        {
            RepositoryPerformances.DeletePerformance(id);

            return RedirectToPage();
        }

        // This method is called when the form is submitted to edit a performance.
        // It retrieves the performance by its ID, populates the properties with the performance data, and then returns the page to display the edit form with the existing data.
        public IActionResult OnPostEdit(int id)
        {
            Performance performance = RepositoryPerformances.GetPerformanceById(id);
            if (performance != null)
            {
                EditId = performance.Id;
                Title = performance.Title;
                City = performance.City;
                PerformanceDate = performance.PerformanceDate;
                AdultTicketPrice = performance.AdultTicketPrice;
                ChildTicketPrice = performance.ChildTicketPrice;
                VipTicketPrice = performance.VipTicketPrice;
                Description = performance.Description;
                SelectedArtists = new List<string>();
                foreach (Artist artist in performance.Artists)
                {
                    SelectedArtists.Add(artist.StageName);
                }
            }
            Performances = RepositoryPerformances.GetAllPerformances();
            Artists = RepositoryPerformances.GetAllArtists();
            return Page();
        }
    }
}
