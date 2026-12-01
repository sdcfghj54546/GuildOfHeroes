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

guild.Heroes.Add(yaroslav);
guild.Heroes.Add(anastasia);
guild.Heroes.Add(artem);
guild.Heroes.Add(alexander);
guild.Heroes.Add(sergey);

Console.WriteLine($">>> {guild.Name}: перекличка <<<");
Console.WriteLine($"Участников: {guild.Heroes.Count}");

if (guild.Heroes.Count > 0)
{
    Console.WriteLine($"Первый: {guild.Heroes[0].Name}");
    Console.WriteLine($"Последний: {guild.Heroes[guild.Heroes.Count - 1].Name}");
}

Console.WriteLine();

foreach (Hero hero in guild.Heroes)
{
    Console.WriteLine(hero.GetInfo());
    Console.WriteLine();
}

int strongCount = 0;
foreach (Hero hero in guild.Heroes)
{
    if (hero.Health >= 120)
    {
        strongCount++;
    }
}
Console.WriteLine($"Могут нести тяжёлые ящики (здоровье от 120): {strongCount}");

if (guild.Heroes.Count > 0)
{
    Hero strongest = guild.Heroes[0];
    foreach (Hero hero in guild.Heroes)
    {
        if (hero.Health > strongest.Health)
        {
            strongest = hero;
        }
    }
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

Console.WriteLine("\n--- Работа с коллекцией (Список) ---");

List<Game> games = new List<Game>();
games.Add(game1);
games.Add(game2);
games.Add(game3);

Console.WriteLine($"Всего игр в каталоге: {games.Count}");
if (games.Count > 0)
{
    Console.WriteLine($"Первая в списке: {games[0].Title}");
    Console.WriteLine($"Последняя в списке: {games[games.Count - 1].Title}");
}

Console.WriteLine("\nСписок всех игр:");
foreach (Game g in games)
{
    Console.WriteLine($"- {g.Title} (Рейтинг: {g.Rating})");
}

Game game4 = new Game("The Witcher 3", "RPG", 2015, 9.9);
games.Add(game4);
Console.WriteLine($"\nДобавлена 4-я игра. Новое количество: {games.Count}");

int highRatedCount = 0;
foreach (Game g in games)
{
    if (g.Rating > 9.0)
    {
        highRatedCount++;
    }
}
Console.WriteLine($"Игр с рейтингом выше 9.0: {highRatedCount}");

Console.WriteLine($"\nРейтинг Майнкрафта до изменения: {games[1].Rating}");
game2.ChangeRating(9.9);
Console.WriteLine($"Рейтинг Майнкрафта через список после изменения: {games[1].Rating}");