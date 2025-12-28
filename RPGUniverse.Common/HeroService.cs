using System;
using System.Collections.Generic;
using System.Linq;

namespace RPGUniverse.Common
{
    public interface ICrudService<T>
    {
        void Create(T element);
        T Read(Guid id);
        IEnumerable<T> ReadAll();
        void Update(T element);
        void Remove(T element);
    }

    public class HeroService : ICrudService<Hero>
    {
        private readonly List<Hero> _heroes = new List<Hero>();

        public void Create(Hero element) => _heroes.Add(element);
        public Hero Read(Guid id) => _heroes.FirstOrDefault(h => h.Id == id);
        public IEnumerable<Hero> ReadAll() => _heroes;
        public void Update(Hero element) { }
        public void Remove(Hero element) => _heroes.Remove(element);
    }
}