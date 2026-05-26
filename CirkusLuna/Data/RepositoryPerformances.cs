using CirkusLuna.Logic;

namespace CirkusLuna.Data
{
    public static class RepositoryPerformances
    {
        private static List<Logic.Artist> artists = new List<Logic.Artist>();
        private static List<Logic.Performance> performances = new List<Logic.Performance>();
        public static bool AddArtist(string artistName, string stageName, string job)
        {
            foreach (Logic.Artist artist in artists)
            {
                if (artist.StageName == stageName)
                {
                    return false;
                }
            }
            artists.Add(new Logic.Artist(artistName, stageName, job));
            return true;

        }
        public static bool DeleteArtist(string stageName)
        {
            foreach (Logic.Artist artist in artists)
            {
                if (artist.StageName == stageName)
                {
                    artists.Remove(artist);
                    return true;
                }
            }
            return false;

        }

            public static List<Logic.Artist> GetAllArtists()
            {

                return artists;
            }
    }
}
