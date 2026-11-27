// Probe.Run();
Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);
Hero sergey = new Hero("Сергей", 110);
alexander.TakeDamage(10);
alexander.Heal(10);
Guild guild = new Guild("Гильдия героев");
guild.AddHero(yaroslav);
guild.AddHero(anastasia);
guild.AddHero(artem);
guild.AddHero(alexander);
guild.AddHero(sergey);
Console.WriteLine($">>> {guild.Name}: участников {guild.MemberCount} <<<");
Console.WriteLine();
QuestBoard board = new QuestBoard(guild);
Quest floatQuest = new Quest(101, "Вернуть поплавок", 100, 30);
Console.WriteLine($"Поручение добавлено: {board.AddQuest(floatQuest)}");
Console.WriteLine($">>> №{floatQuest.Id}: {floatQuest.Title} <<<");
Console.WriteLine($"Назначение Сергея: {board.TryAssign(101, " сЕрГеЙ ")}");
Hero? assigned = floatQuest.AssignedHero;
if (assigned != null) {
    Console.WriteLine($"Исполнитель: {assigned.Name}");
}
Console.WriteLine($"Опыт после назначения: {sergey.Experience}");
Console.WriteLine($"Завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после завершения: {sergey.Experience}");
Console.WriteLine($"Повторное завершение: {board.TryComplete(101)}");
Console.WriteLine($"Опыт после повтора: {sergey.Experience}");
Console.WriteLine();
Console.WriteLine(floatQuest.GetInfo());
Console.WriteLine(sergey.GetInfo());

//Задание 4
// Game GTA5 = new Game("GTA5", "Rockstar Games", 2013);
// Game CS2 = new Game("Counter-Strike 2", "VALVE", 2023);
// Game ER = new Game("ELDEN RING", "FromSoftware", 2022);
// Game Portal = new Game("Portal", "VALVE", 2007);
// Portal.mut_rating(4.9);
// Console.WriteLine($"До действий: {GTA5.Rating}");
// GTA5.mut_rating(-1.0);
// Console.WriteLine($"После mut_rating(-1.0): {GTA5.Rating}");
// GTA5.mut_rating(1.0);
// Console.WriteLine($"После mut_rating(1.0): {GTA5.Rating}");
// Console.WriteLine();
// Library library = new Library("Игры");
// library.AddGame(GTA5);
// library.AddGame(CS2);
// library.AddGame(ER);
// library.AddGame(Portal);
// List<Game> games = library.GetGames();
// if (library.GameCount > 0)
// {
//     Console.WriteLine($"Всего: {library.GameCount}");
//     Console.WriteLine($"1ый элемент: {games[0].Name}");
//     Console.WriteLine($"2ой элемент: {games[library.GameCount - 1].Name}");
// }
// Console.WriteLine();

// int c = 0;
// foreach (Game i in games) {
//     if (i.Developer == "VALVE") {
//         c++;
//     }
//     Console.WriteLine(i.GetInfo());
//     Console.WriteLine();
// }
// Console.WriteLine($"Кол-во игр от VALVE: {c}");
// CS2.mut_rating(1.2);
// Console.WriteLine($"Рейтинг CS2: {games[1].Rating}");

// Game? found = library.FindByName("gta5");
// if (found != null) {
//     Console.WriteLine($"Найдена по запросу gta5: {found.Name}");
// } else {
//     Console.WriteLine("По запросу gta5 никого нет.");
// }
// Console.WriteLine($"Повтор GTA5 принят: {library.AddGame(new Game("gta5", "Rockstar Games", 2013))}");
// Console.WriteLine($"Удалён отсутствующий: {library.RemoveByName("gta5")}");
// Console.WriteLine($"Игр после проверок: {library.GameCount}");
// Console.WriteLine($"С рейтингом от 4.0: {library.CountHighlyRated(4.0)}");
// Console.WriteLine();
// Console.WriteLine(">>> Выдача игры <<<");
// GameTransfer taker = new GameTransfer(1, "Артём", 12);
// Game? Fgame = library.FindByName("Portal");
// Console.WriteLine($"Старт: {taker.TryStart(Fgame, 15)}");
// Console.WriteLine($"Игру взяли: {Fgame.IsAvailable}");
// Console.WriteLine($"Повторный старт: {taker.TryStart(Fgame, 15)}");
// Console.WriteLine($"Завершение: {taker.TryFinish()}");
// Console.WriteLine($"Игру вернули: {Fgame.IsAvailable}");
// Console.WriteLine($"Повторное завершение: {taker.TryFinish()}");