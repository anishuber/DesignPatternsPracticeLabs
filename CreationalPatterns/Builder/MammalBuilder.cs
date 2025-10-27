using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.Builder
{
    public class MammalBuilder : IAnimalBuilder
    {
        private Animal _animal = new();
        public void Reset() => _animal = new Animal();
        public void SetType() => _animal.Type = "mammal";
        public void SetSkin() => _animal.Skin = "fur";
        public void SetDiet(string diet) => _animal.Diet = diet;
        public Animal Spawn() => _animal;
    }
}
