public class GameTransfer {
    public int Id { get; private set; }
    public string Player { get; private set; }
    public int MinAge { get; private set; }
    public Game? TakenGame { get; private set; }
    public bool IsFinished { get; private set; }
    public GameTransfer(int id, string player, int minAge) {
        Id = id;

        if (string.IsNullOrWhiteSpace(player)) {
            Player = "Безымянный";
        } else {
            Player = player.Trim();
        }

        MinAge = minAge;
        if (MinAge < 0) {
            MinAge = 0;
        }
        TakenGame = null;
        IsFinished = false;
    }

    public bool TryStart(Game game, int playerAge) {
        if (IsFinished) {
            return false;
        }
        if (TakenGame != null) {
            return false;
        }
        if (!game.IsAvailable) {
            return false;
        }
        if (playerAge < MinAge) {
            return false;
        }
        TakenGame = game;
        game.Return(false);
        return true;
    }
    public bool TryFinish() {
        if (IsFinished) {
            return false;
        }
        Game? game = TakenGame;
        if (game == null) {
            return false;
        }
        game.Return(true);
        IsFinished = true;
        return true;
    }
}