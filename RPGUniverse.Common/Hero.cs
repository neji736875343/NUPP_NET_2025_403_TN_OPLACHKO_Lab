using System;

namespace RPGUniverse.Common
{
    public class Hero : GameEntity
    {
        public string HeroClass { get; set; } = string.Empty;
        public int Health { get; set; }
        public int Mana { get; set; }

        public delegate void LevelHandler(string message);
        public event LevelHandler? OnLevelUp;

        public Hero(string name, string heroClass)
        {
            Name = name;
            HeroClass = heroClass;
            Health = 100;
            Mana = 50;
            Level = 1;
        }

        public void GainLevel()
        {
            Level++;
            OnLevelUp?.Invoke($"{Name} отримав новий рівень: {Level}!");
        }
    }
}