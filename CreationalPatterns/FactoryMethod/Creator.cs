using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CreationalPatterns.FactoryMethod
{
    public abstract class Creator
    {
        public abstract IEmployee CreateEmployee();
        public string AnswerSensitiveQuestion() => $"I don't know why it's happening. {CreateEmployee().MakeExcuse()}";
    }
}
