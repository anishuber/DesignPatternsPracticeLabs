using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.Builder
{
    public interface IAnimalBuilder
    {
        void Reset();
        void SetType();
        void SetSkin();
        void SetDiet(string diet);
        Animal Spawn();
    }
}
