Console.OutputEncoding = System.Text.Encoding.UTF8;

Hero yaroslav = new Hero("Ярослав", 100);
Hero anastasia = new Hero("Анастасия", 90);
Hero artem = new Hero("Артём", 120);

Console.WriteLine($"До вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");
yaroslav.TakeDamage(25);

anastasia.TakeDamage(30);
Console.WriteLine($"После вызовов: {yaroslav.Health}, {anastasia.Health}, {artem.Health}");

yaroslav.TakeDamage(-20);
Console.WriteLine($"После неверного урона: {yaroslav.Health}");

artem.TakeDamage(200);
Console.WriteLine($"После сильного урона, Артём: {artem.Health}");

yaroslav.Heal(10);
yaroslav.GainExperience(40);
yaroslav.GainExperience(25);

Console.WriteLine($"После лечения, Ярослав: {yaroslav.Health}");
Console.WriteLine($"Опыт Ярослава: {yaroslav.Experience}");

//Самостоятельное

// Console.WriteLine("\nМой проект: Каталог игр");

// Game game1 = new Game("Genshin  Impact", "ARPG", 2020, 9.8);
// Game game2 = new Game("Майнкрафт", "Песочница", 2011, 9.0);
// Game game3 = new Game("Mobile Legends Bang Bang", "MOBA", 2016, 8.5);

// Console.WriteLine($"Игра 1: {game1.Title}, Жанр: {game1.Genre}, Год: {game1.Year}, Рейтинг: {game1.Rating}, Пройдена: {game1.Complete}");
// Console.WriteLine($"Игра 2: {game2.Title}, Жанр: {game2.Genre}, Год: {game2.Year}, Рейтинг: {game2.Rating}, Пройдена: {game2.Complete}");
// Console.WriteLine($"Игра 3: {game3.Title}, Жанр: {game3.Genre}, Год: {game3.Year}, Рейтинг: {game3.Rating}, Пройдена: {game3.Complete}");
