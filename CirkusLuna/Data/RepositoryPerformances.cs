using CirkusLuna.Logic;

namespace CirkusLuna.Data
{
    public static class RepositoryPerformances
    {
        private static List<Performance> performances = new List<Performance>();

        private static int nextId = 1;

        // Static constructor to initialize the repository with some sample data.
        static RepositoryPerformances()
        {
            performances.Add(
                new Performance(nextId, "Cirkus Luna Sommer Show", "København", new DateTime(2026, 6, 12), new List<Artist>(), 250, 150, 500, "Sommerforestilling for hele familien"));

            nextId++;

            performances.Add(
                new Performance(nextId, "Luna Vinter Show", "Odense", new DateTime(2026, 12, 5), new List<Artist>(), 300, 175, 600, "Vintershow med akrobatik og ildshow"));
            nextId++;
        }

        private static List<Artist> artists = new List<Artist>();
        public static bool AddArtist(string artistName, string stageName, string job)
        {
            foreach (Artist artist in artists)
            {
                if (artist.StageName == stageName)
                {
                    return false;
                }
            }
            artists.Add(new Artist(artistName, stageName, job));
            return true;

        }

        public static bool DeleteArtist(string stageName)
        {
            foreach (Artist artist in artists)
            {
                if (artist.StageName == stageName)
                {
                    artists.Remove(artist);
                    return true;
                }
            }
            return false;
        }

        public static List<Artist> GetAllArtists()
        {
            return artists;
        }

        public static List<Performance> GetAllPerformances()
        {
            return performances;
        }

        public static bool AddPerformance(string title, string city, DateTime performanceDate, List<Artist> artists, double adultTicketPrice, double childTicketPrice, double vipTicketPrice, string description)
        {
            performances.Add(new Performance(nextId, title, city, performanceDate, artists, adultTicketPrice, childTicketPrice, vipTicketPrice, description));
            nextId++;
            return true;
        }

        public static Performance GetPerformanceById(int id)
        {
            foreach (Performance performance in performances)
            {
                if (performance.Id == id)
                {
                    return performance;
                }
            }
            return null;
        }

        public static bool DeletePerformance(int id)
        {
            foreach (Performance performance in performances)
            {
                if (performance.Id == id)
                {
                    performances.Remove(performance);
                    return true;
                }
            }
            return false;
        }

        public static bool UpdatePerformance(int id, string title, string city, DateTime performanceDate, List<Artist> artists, double adultTicketPrice, double childTicketPrice, double vipTicketPrice, string description)
        {
            foreach (Performance performance in performances)
            {
                if (performance.Id == id)
                {
                    performance.Title = title;
                    performance.City = city;
                    performance.PerformanceDate = performanceDate;
                    performance.Artists = artists;
                    performance.AdultTicketPrice = adultTicketPrice;
                    performance.ChildTicketPrice = childTicketPrice;
                    performance.VipTicketPrice = vipTicketPrice;
                    performance.Description = description;
                    return true;
                }
            }
            return false;
        }
    }
}


