Console.OutputEncoding = System.Text.Encoding.UTF8;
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

List<Hero> members = guild.GetMembers();

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {members.Count}");

if (guild.MemberCount > 0)
{
    Console.WriteLine($"Первый: {members[0].Name}");
    Console.WriteLine($"Последний: {members[members.Count - 1].Name}");
}

Console.WriteLine();

foreach (Hero hero in members)
{
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

Console.WriteLine("\nПроверки");
Console.WriteLine($"Повтор Александра принят: {guild.AddHero(alexander)}");
Console.WriteLine($"Удалён отсутствующий: {guild.RemoveHero("Борис")}");
Console.WriteLine($"Участников после проверок: {guild.MemberCount}");

Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {guild.CountHealthy(120)}");

Hero? strongest = guild.FindStrongest();
if (strongest != null)
{
    Console.WriteLine($"Самый здоровый: {strongest.Name} ({strongest.Health})");
}



//Самостоятельное

Console.WriteLine("\nМой проект: Каталог игр");

Game game1 = new Game("Genshin Impact", "ARPG", 2020, 9.8);
Game game2 = new Game("Майнкрафт", "Песочница", 2011, 9.0);
Game game3 = new Game("Mobile Legends Bang Bang", "MOBA", 2016, 8.5);

Console.WriteLine($"Игра 1: {game1.Title}, Жанр: {game1.Genre}, Год: {game1.Year}, Рейтинг: {game1.Rating}, Пройдена: {game1.Complete}");
Console.WriteLine($"Игра 2: {game2.Title}, Жанр: {game2.Genre}, Год: {game2.Year}, Рейтинг: {game2.Rating}, Пройдена: {game2.Complete}");
Console.WriteLine($"Игра 3: {game3.Title}, Жанр: {game3.Genre}, Год: {game3.Year}, Рейтинг: {game3.Rating}, Пройдена: {game3.Complete}");

Console.WriteLine("\nПроверка изменения рейтинга");
Console.WriteLine($"Текущий рейтинг Genshin: {game1.Rating}");
game1.ChangeRating(9.5);
Console.WriteLine($"После допустимого вызова (9.5): {game1.Rating}");
game1.ChangeRating(-5);
Console.WriteLine($"После недопустимого вызова (-5): {game1.Rating}");

Console.WriteLine("\nПроверка каталога игр (GameCatalog)");

GameCatalog catalog = new GameCatalog();

Console.WriteLine($"Добавление Genshin: {catalog.AddGame(game1)}");
Console.WriteLine($"Добавление Minecraft: {catalog.AddGame(game2)}");

Game duplicateGame = new Game("Genshin Impact", "RPG", 2020, 5.0);
Console.WriteLine($"Добавление дубликата Genshin: {catalog.AddGame(duplicateGame)}");

Game? foundGame = catalog.FindGameByTitle("  genshin impact  ");
if (foundGame != null)
{
    Console.WriteLine($"Найденная игра: {foundGame.Title} (Рейтинг: {foundGame.Rating})");
}

Game? missingGame = catalog.FindGameByTitle("Cyberpunk 2077");
if (missingGame == null)
{
    Console.WriteLine("Поиск Cyberpunk 2077: не найдена (вернулся null).");
}

Console.WriteLine($"Игр с рейтингом 9.0 и выше: {catalog.CountHighRated(9.0)}");

Console.WriteLine($"Удаление Майнкрафта: {catalog.RemoveGame("Майнкрафт")}");
Console.WriteLine($"Количество игр в каталоге после удаления: {catalog.GameCount}");