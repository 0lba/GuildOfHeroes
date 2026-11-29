public class Library
{
    public string Name { get; private set; }
    private List<Game> _games = new List<Game>();
    private List<GameTransfer> _transfers = new List<GameTransfer>();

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
        foreach (Game i in _games)
        {
            if (i.Name.ToLower() == searchName.ToLower())
            {
                return i;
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
        return new List<Game>(_games);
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
    public void AddTransfer(GameTransfer transfer)
    {
        _transfers.Add(transfer);
    }

    public List<GameTransfer> GetTransfers()
    {
        return new List<GameTransfer>(_transfers);
    }

    public bool IsGameTaken(Game game)
    {
        foreach (GameTransfer transfer in _transfers)
        {
            if (transfer.Status == TransferStatus.Active && transfer.TakenGame == game)
            {
                return true;
            }
        }
        return false;
    }
}