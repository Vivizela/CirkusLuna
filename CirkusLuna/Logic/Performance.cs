using CirkusLuna.Data;
namespace CirkusLuna.Logic
    
{
    public class Performance
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string City { get; set; }

        public DateTime PerformanceDate { get; set; }
        public List<Artist> Artists { get; set; }

        public int RegularSeatCapacity { get; set; }

        public int VipSeatCapacity { get; set; }

        public int ReservedRegularSeats { get; set; }

        public int ReservedVipSeats { get; set; }

        public double AdultTicketPrice { get; set; }

        public double ChildTicketPrice { get; set; }

        public double VipTicketPrice { get; set; }

        public string Description { get; set; }

        public List<Ticket> Tickets { get; set; } = new List<Ticket>();

        public Performance(int id, string title, string city, DateTime performanceDate, List<Artist> artists, double adultTicketPrice, double childTicketPrice, double vipTicketPrice, string description)
        {
            Id = id;
            Title = title;
            City = city;
            PerformanceDate = performanceDate;
            Artists = artists;
            RegularSeatCapacity = 150;
            VipSeatCapacity = 10;
            ReservedRegularSeats = 0;
            ReservedVipSeats = 0;
            AdultTicketPrice = adultTicketPrice;
            ChildTicketPrice = childTicketPrice;
            VipTicketPrice = vipTicketPrice;
            Description = description;
        }

        /// <summary>
        /// Adds a ticket to the performance.
        /// Returns true if the ticket was added successfully, false if there are not enough seats available.
        /// </summary>
        public bool AddTicket(Ticket ticket)
        {
            int regularTickets = ticket.AdultTickets + ticket.ChildTickets;

            if (ReservedRegularSeats + regularTickets >
                RegularSeatCapacity)
            {
                return false;
            }

            if (ReservedVipSeats + ticket.VipTickets > VipSeatCapacity)
            {
                return false;
            }

            Tickets.Add(ticket);
            ReservedRegularSeats += regularTickets;
            ReservedVipSeats += ticket.VipTickets;
            return true;
        }
    }
}
