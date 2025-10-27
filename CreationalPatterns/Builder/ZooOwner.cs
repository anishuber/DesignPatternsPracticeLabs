using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.Builder
{
    public class ZooOwner
    {
        private IAnimalBuilder _builder;
        public ZooOwner(IAnimalBuilder builder)
        {
            _builder = builder;
        }
                public void SetBuilder(IAnimalBuilder builder) => _builder = builder;

        public void ConstructHerbivore()
        {
            _builder.Reset();
            _builder.SetType();
            _builder.SetSkin();
            _builder.SetDiet("herbivore");
        }

        public void ConstructCarnivore()
        {
            _builder.Reset();
            _builder.SetType();
            _builder.SetSkin();
            _builder.SetDiet("carnivore");
        }
    }
}
