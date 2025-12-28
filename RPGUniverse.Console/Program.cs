using System;
using RPGUniverse.Common;

var heroService = new HeroService();
var myHero = new Hero("Alaric", "Warrior");

myHero.OnLevelUp += (message) =>
{
    Console.WriteLine($">>> ГРА: {message}");
};

heroService.Create(myHero);
heroService.Create(new Hero("Morgana", "Mage"));

Console.WriteLine("--- Список героїв у грі ---");
foreach (var h in heroService.ReadAll())
{
    Console.WriteLine($"ID: {h.Id} | Ім'я: {h.Name} | Клас: {h.HeroClass}");
}

Console.WriteLine("\n--- Прокачування героя ---");
myHero.GainLevel();

Console.WriteLine($"\nВсього сутностей створено у грі: {GameEntity.TotalEntitiesCreated}");

Console.WriteLine("\nРоботу завершено. Натисніть будь-яку клавішу...");
Console.ReadKey();