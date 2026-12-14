namespace TaloGameServices
{
    [System.Serializable]
    public class PlayersSearchResponse
    {
        public Player[] players;

        // the number of players the server returned for this search
        // a search returns at most 25 players, the most recently seen first
        public int count;

        public int itemsPerPage;
        public bool isLastPage;
    }
}
