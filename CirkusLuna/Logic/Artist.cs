namespace CirkusLuna.Logic
{
    public class Artist
    {
        public string ArtistName { get; set; }

        public string StageName { get; set; }

        public string Job { get; set; }

        public Artist(string artistName, string stageName, string job)
        {
            ArtistName = artistName;
            StageName = stageName;
            Job = job;
        }
    }
}
