Console.OutputEncoding = System.Text.Encoding.UTF8;

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);
Hero alexander = new Hero("   Александр   ", 150);

alexander.TakeDamage(10);
alexander.Heal(10);

Console.WriteLine("»> Участники готовы «<");
Console.WriteLine();
Console.WriteLine(yaroslav.GetInfo());
Console.WriteLine();
Console.WriteLine(anastasia.GetInfo());
Console.WriteLine();
Console.WriteLine(artem.GetInfo());
Console.WriteLine();
Console.WriteLine(alexander.GetInfo());
Console.WriteLine($"Предел здоровья Александра: {alexander.MaxHealth}");

//Самостоятельное

Console.WriteLine("\nМой проект: Каталог игр");

Game game1 = new Game("Genshin  Impact", "ARPG", 2020, 9.8);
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
