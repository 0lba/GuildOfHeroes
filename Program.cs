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
// Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
// Console.WriteLine();
// QuestBoard board = new QuestBoard(guild);
// board.AddQuest(new Quest(101, "Вернуть поплавок", 100, 30));
// board.TryAssign(101, "Сергей");
// board.TryComplete(101);

// board.AddQuest(new Quest(102, "Проверить нижнюю площадку", 100, 10));
// board.AddQuest(new Quest(103, "Снять мерки для насоса больницы", 100, 20));
// board.AddQuest(new Quest(104, "Обследовать ответвление", 100, 15));

// Console.WriteLine($"Сергей на №102: {board.TryAssign(102, "Сергей")}");
// Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
// Console.WriteLine($"Отмена №102: {board.TryCancel(102)}");
// Console.WriteLine($"Сергей на №103: {board.TryAssign(103, "Сергей")}");
// Console.WriteLine($"Завершение №103: {board.TryComplete(103)}");
// Console.WriteLine($"Ярослав на №104: {board.TryAssign(104, "Ярослав")}");
// Console.WriteLine($"Удалить Сергея: {board.TryRemoveMember("Сергей")}");

// Console.WriteLine();
// List<Quest> quests = board.GetQuests();
// foreach (Quest quest in quests) {
//     Console.WriteLine(quest.GetInfo());
// }
// Console.WriteLine($"Открыто: {board.CountByStatus(QuestStatus.Open)}, назначено: {board.CountByStatus(QuestStatus.Assigned)}, выполнено: {board.CountByStatus(QuestStatus.Completed)}, отменено: {board.CountByStatus(QuestStatus.Cancelled)}");
// Quest? yaroslavQuest = board.FindActiveQuest("Ярослав");
// if (yaroslavQuest != null) {
//     Console.WriteLine($"Ярослав сейчас: №{yaroslavQuest.Id} «{yaroslavQuest.Title}»");
// }

// Quest? sergeyQuest = board.FindActiveQuest("Сергей");
// if (sergeyQuest == null) {
//     Console.WriteLine("Сергей сейчас: свободен");
// }
// Console.WriteLine();
// Console.WriteLine(sergey.GetInfo());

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
Console.WriteLine();
Console.WriteLine(">>> Выдача игры <<<");
Game? portal = library.FindByName("Portal");
GameTransfer taker1 = new GameTransfer(1, "Артём", 12);
library.AddTransfer(taker1);
Console.WriteLine($"Старт №1: {taker1.TryStart(portal, 15, library)}");
Console.WriteLine($"Портал занят: {library.IsGameTaken(portal)}");
GameTransfer taker2 = new GameTransfer(2, "Ярослав", 10);
library.AddTransfer(taker2);
Console.WriteLine($"Старт №2 (та же игра): {taker2.TryStart(portal, 15, library)}");
Console.WriteLine($"Отмена №1: {taker1.TryCancel()}");
Console.WriteLine($"Портал занят после отмены: {library.IsGameTaken(portal)}");
Console.WriteLine($"Старт №2 после отмены: {taker2.TryStart(portal, 15, library)}");
Console.WriteLine($"Завершение №2: {taker2.TryFinish()}");
Console.WriteLine($"Портал занят после завершения: {library.IsGameTaken(portal)}");