public class Game {
    public string Name { get; private set; }
    public string Developer { get; private set; }
    public int Release_Year { get; private set; }
    public double Rating { get; private set; }
    public bool IsAvailable {get; private set; }

    public Game(string name, string developer, int year) {
        Name = name;
        Developer = developer;
        Release_Year = year;
        Rating = 0.0;
        IsAvailable = true;
    }
    public void Return(bool a) {
        IsAvailable = a;
    }
    public void mut_rating(double a) {
        if (a < 0.0 || a > 5.0) {
            return;
        }
        Rating = a;
    }
    public string GetInfo() {
        return $">>> {Name} <<<\n" +
               $"Разработчик: {Developer}\n" +
               $"Год релиза: {Release_Year}\n" +
               $"Рейтинг: {Rating}";
    }
}