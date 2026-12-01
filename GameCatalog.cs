public class GameCatalog
{

    private List<Game> _games = new List<Game>();

    public bool AddGame(Game game)
    {
        if (FindGameByTitle(game.Title) != null)
        {
            return false;
        }
        _games.Add(game);
        return true;
    }

    public Game? FindGameByTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title)) return null;

        string searchTitle = title.Trim();
        foreach (Game g in _games)
        {
            if (string.Equals(g.Title, searchTitle, StringComparison.OrdinalIgnoreCase))
            {
                return g;
            }
        }
        return null;
    }

    public bool RemoveGame(string title)
    {
        Game? game = FindGameByTitle(title);
        if (game == null) return false;
        return _games.Remove(game);
    }

    public List<Game> GetGames()
    {
        List<Game> copy = new List<Game>();
        foreach (Game g in _games)
        {
            copy.Add(g);
        }
        return copy;
    }

    public int GameCount
    {
        get { return _games.Count; }
    }

    public int CountHighRated(double minRating)
    {
        int count = 0;
        foreach (Game g in _games)
        {
            if (g.Rating >= minRating)
            {
                count++;
            }
        }
        return count;
    }
}