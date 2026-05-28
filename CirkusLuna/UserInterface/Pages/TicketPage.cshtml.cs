using CirkusLuna.Data;
using CirkusLuna.Logic;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
namespace CirkusLuna.UserInterface.Pages
{
    public class TicketPageModel : PageModel
    {
        [BindProperty(SupportsGet = true)]
        public string SortBy { get; set; }

        [BindProperty]
        public int PerformanceId { get; set; }

        [BindProperty]
        public string CustomerName { get; set; }

        [BindProperty]
        public string Email { get; set; }

        [BindProperty]
        public int AdultTickets { get; set; }

        [BindProperty]
        public int ChildTickets { get; set; }

        [BindProperty]
        public int VipTickets { get; set; }

        [BindProperty(SupportsGet = true)]
        public string SearchCity { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? SearchDate { get; set; }

        public string Message { get; set; }

        public bool IsError { get; set; }

        public List<Performance> Performances { get; set; }

        public void OnGet()
        {
            Performances = RepositoryPerformances.GetAllPerformances();
            if (SortBy == "date")
            {
                // Sorts the performances by their performance date in ascending order using the built-in sort method and a comparison method.
                Performances.Sort(CompareByDate);
            }

            if (SortBy == "city")
            {
                BubbleSortByCity(Performances);
            }

            if (!string.IsNullOrEmpty(SearchCity))
            {
                List<Performance> filteredPerformances = new List<Performance>();

                foreach (Performance performance in Performances)
                {
                    if (performance.City.ToLower().Contains(SearchCity.ToLower()))
                    {
                        filteredPerformances.Add(performance);
                    }
                }

                Performances = filteredPerformances;
            }

            if (SearchDate.HasValue)
            {
                List<Performance> filteredPerformances = new List<Performance>();
                foreach (Performance performance in Performances)
                {
                    if (performance.PerformanceDate.Date == SearchDate.Value.Date)
                    {
                        filteredPerformances.Add(performance);
                    }
                }
                Performances = filteredPerformances;
            }
        }

        /// <summary>
        /// Compares two performances by their performance date for sorting purposes.
        /// </summary>
        public int CompareByDate(Performance first, Performance second)
        {
            return first.PerformanceDate.CompareTo(second.PerformanceDate);
        }

        /// <summary>
        /// Sorts the performances by city using the bubble sort algorithm alphabetically.
        /// </summary>
        public void BubbleSortByCity(List<Performance> performances)
        {
            int n = performances.Count;
            bool swapped = true;
            //It will keep iterating through the list until no swaps are made, which means the list is sorted.
            while (swapped)
            {
                swapped = false;
                for (int i = 0; i < n - 1; i++)
                {
                    if (performances[i].City.CompareTo(performances[i + 1].City) > 0)
                    {
                        Performance temporaryPerformance = performances[i];
                        performances[i] = performances[i + 1];
                        performances[i + 1] = temporaryPerformance;
                        swapped = true;
                    }
                }
                //After each pass, the largest element is moved to the end of the list, so we can reduce the number of comparisons for the next pass.
                n -= 1;
            }
        }

        public IActionResult OnPostOrderTicket()
        {
            Performance performance =
                RepositoryPerformances.GetPerformanceById(PerformanceId);

            // If the performance exists, it calculates the total price based on the number of tickets and their respective prices, creates a new ticket, and attempts to add it to the performance.
            // It then sets a success or error message based on whether the ticket was successfully added.
            if (performance != null)
            {
                double totalPrice = (AdultTickets * performance.AdultTicketPrice) + (ChildTickets * performance.ChildTicketPrice) + (VipTickets * performance.VipTicketPrice);
                Ticket ticket = new Ticket(performance.Tickets.Count + 1, CustomerName, Email, AdultTickets, ChildTickets, VipTickets, totalPrice);
                bool success = performance.AddTicket(ticket);

                if (success)
                {
                    Message = "Billetter blev bestilt!";
                    IsError = false;
                }
                else
                {
                    Message = "Der er ikke nok ledige pladser.";
                    IsError = true;
                }
            }
            Performances = RepositoryPerformances.GetAllPerformances();
            return Page();
        }
    }
}
