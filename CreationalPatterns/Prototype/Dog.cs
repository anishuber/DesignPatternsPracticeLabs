using CreationalPatterns.Builder;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.Prototype
{
    public class Dog : IPrototype<Dog>
    {
        public string Name { get; set; }
        public string Breed { get; set; }
        public int Age { get; set; }
        public Owner Owner { get; set; }

       
        public Dog Clone()
        {
            Dog clonedDog = (Dog)this.MemberwiseClone();
            clonedDog.Owner = new Owner { Name = this.Owner.Name, PhoneNumber = this.Owner.PhoneNumber };
            return clonedDog;
        }

        public override string ToString()
        {
            return $"{this.Name} is a {this.Age}-year-old {this.Breed}. COntact owner: {this.Owner.PhoneNumber} ({this.Owner.Name})";
        }
    }
}
