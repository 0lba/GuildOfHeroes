public class Library
{
    public string Name { get; private set; }
    private List<Game> _games = new List<Game>();

    public Library(string name)
    {
        Name = name;
    }
     public int GameCount
    {
        get { return _games.Count; }
    }

    public bool AddGame(Game game)
    {
        if (FindByName(game.Name) != null)
        {
            return false;
        }
        _games.Add(game);
        return true;
    }

    public Game? FindByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return null;
        }
        string searchName = name.Trim();
        foreach (Game game in _games)
        {
            if (string.Equals(game.Name, searchName, StringComparison.OrdinalIgnoreCase))
            {
                return game;
            }
        }
        return null;
    }

    public bool RemoveByName(string name)
    {
        Game? game = FindByName(name);
        if (game == null)
        {
            return false;
        }
        return _games.Remove(game);
    }

    public List<Game> GetGames()
    {
        List<Game> result = new List<Game>();
        foreach (Game game in _games)
        {
            result.Add(game);
        }
        return result;
    }

    public int CountHighlyRated(double minimum)
    {
        int count = 0;
        foreach (Game game in _games)
        {
            if (game.Rating >= minimum)
            {
                count += 1;
            }
        }
        return count;
    }
}