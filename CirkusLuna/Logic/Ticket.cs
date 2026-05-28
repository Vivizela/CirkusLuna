namespace CirkusLuna.Logic
{
    public class Ticket
    {
        public int Id { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public int AdultTickets { get; set; }

        public int ChildTickets { get; set; }

        public int VipTickets { get; set; }

        public double TotalPrice { get; set; }

        public Ticket(int id, string customerName, string email, int adultTickets, int childTickets, int vipTickets, double totalPrice)
        {
            Id = id;
            CustomerName = customerName;
            Email = email;
            AdultTickets = adultTickets;
            ChildTickets = childTickets;
            VipTickets = vipTickets;
            TotalPrice = totalPrice;
        }
    }
}
