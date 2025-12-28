using System;

namespace RPGUniverse.Common
{
    public abstract class GameEntity
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public int Level { get; set; }

        public static int TotalEntitiesCreated;

        static GameEntity()
        {
            TotalEntitiesCreated = 0;
        }

        protected GameEntity()
        {
            TotalEntitiesCreated++;
        }
    }
}