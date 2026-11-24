// Probe.Run();
// Hero yaroslav = new Hero("Ярослав", 100);
// Hero anastasia = new Hero("Анастасия", 90);
// Hero artem = new Hero("Артём", 120);
// Hero alexander = new Hero("   Александр   ", 150);
// Hero sergey = new Hero("Сергей", 110);
// alexander.TakeDamage(10);
// alexander.Heal(10);
// Guild guild = new Guild("Гильдия героев");
// guild.AddHero(yaroslav);
// guild.AddHero(anastasia);
// guild.AddHero(artem);
// guild.AddHero(alexander);
// guild.AddHero(sergey);
// List<Hero> members = guild.GetMembers();
// Console.WriteLine($">>> {guild.Name}: перекличка <<<");
// Console.WriteLine($"Участников: {guild.MemberCount}");
// if (members.Count > 0) {
//     Console.WriteLine($"Первый: {members[0].Name}");
//     Console.WriteLine($"Последний: {members[guild.MemberCount - 1].Name}");
// }
// Console.WriteLine();
// foreach (Hero hero in members) {
//     Console.WriteLine(hero.GetInfo());
//     Console.WriteLine();
// }
// Hero? found = guild.FindHeroByName(" аРтЁм ");
// if (found != null) {
//     Console.WriteLine($"Найден по запросу « аРтЁм »: {found.Name}");
// }
// else {
//     Console.WriteLine("По запросу « аРтЁм » никого нет.");
// }
// Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
// Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
// Console.WriteLine($"Участников после проверок: {guild.MemberCount}");
// Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");
// Hero? strongest = guild.FindStrongest();
// if (strongest != null) {
//     Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
// }
//Задание 4
Game GTA5 = new Game("GTA5", "Rockstar Games", 2013);
Game CS2 = new Game("Counter-Strike 2", "VALVE", 2023);
Game ER = new Game("ELDEN RING", "FromSoftware", 2022);
Game Portal = new Game("Portal", "VALVE", 2007);
Portal.mut_rating(4.9);
Console.WriteLine($"До действий: {GTA5.Rating}");
GTA5.mut_rating(-1.0);
Console.WriteLine($"После mut_rating(-1.0): {GTA5.Rating}");
GTA5.mut_rating(1.0);
Console.WriteLine($"После mut_rating(1.0): {GTA5.Rating}");
Console.WriteLine();
Library library = new Library("Игры");
library.AddGame(GTA5);
library.AddGame(CS2);
library.AddGame(ER);
library.AddGame(Portal);
List<Game> games = library.GetGames();
if (library.GameCount > 0)
{
    Console.WriteLine($"Всего: {library.GameCount}");
    Console.WriteLine($"1ый элемент: {games[0].Name}");
    Console.WriteLine($"2ой элемент: {games[library.GameCount - 1].Name}");
}
Console.WriteLine();

int c = 0;
foreach (Game i in games) {
    if (i.Developer == "VALVE") {
        c++;
    }
    Console.WriteLine(i.GetInfo());
    Console.WriteLine();
}
Console.WriteLine($"Кол-во игр от VALVE: {c}");
CS2.mut_rating(1.2);
Console.WriteLine($"Рейтинг CS2: {games[1].Rating}");

Game? found = library.FindByName("gta5");
if (found != null) {
    Console.WriteLine($"Найдена по запросу gta5: {found.Name}");
} else {
    Console.WriteLine("По запросу gta5 никого нет.");
}
Console.WriteLine($"Повтор GTA5 принят: {library.AddGame(new Game("gta5", "Rockstar Games", 2013))}");
Console.WriteLine($"Удалён отсутствующий: {library.RemoveByName("gta5")}");
Console.WriteLine($"Игр после проверок: {library.GameCount}");
Console.WriteLine($"С рейтингом от 4.0: {library.CountHighlyRated(4.0)}");