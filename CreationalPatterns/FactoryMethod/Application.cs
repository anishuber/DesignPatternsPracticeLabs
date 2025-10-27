using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.FactoryMethod
{
    public class Application
    {
        private readonly Creator _creator;

        public Application(Creator creator)
        {
            _creator = creator;
        }

        public void AnswerSomething()
        {
            Console.WriteLine(_creator.AnswerSensitiveQuestion());
        }
    }
}
