using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TournamentSystem
{
    public class Achievement<T>
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public Func<T, bool> Condition { get; set; }

        public Achievement(string name, string description, Func<T, bool> condition)
        {
            Name = name;
            Description = description;
            Condition = condition;
        }

        public bool CheckAndAward(T entity)
        {
            return Condition(entity);
        }
    }
}
