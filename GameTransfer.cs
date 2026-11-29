public class GameTransfer {
    public int Id { get; private set; }
    public string Player { get; private set; }
    public int MinAge { get; private set; }
    public Game? TakenGame { get; private set; }
    public TransferStatus Status { get; private set; }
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
        Status = TransferStatus.Open;
    }

    public bool TryStart(Game game, int playerAge, Library library) {
        if (Status != TransferStatus.Open) {
            return false;
        }
        if (library.IsGameTaken(game)) {
            return false;
        }
        if (playerAge < MinAge) {
            return false;
        }
        TakenGame = game;
        Status = TransferStatus.Active;
        return true;
    }
    public bool TryFinish() {
        if (Status != TransferStatus.Active) {
            return false;
        }
        Game? game = TakenGame;
        if (game == null) {
            return false;
        }
        Status = TransferStatus.Returned;
        return true;
    }
    public bool TryCancel() {
        if (Status != TransferStatus.Open && Status != TransferStatus.Active){
            return false;
        }
        if (Status == TransferStatus.Active && TakenGame != null) {
            return false;
        }
        Status = TransferStatus.Cancelled;
        return true;
    }
}