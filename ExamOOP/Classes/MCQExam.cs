using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamOOP.Classes
{
    internal class MCQExam : Questions
    {
        public MCQExam()
        {
            Answer = new Answer[3];
            for (int i = 0; i < Answer.Length; i++)
            {
                Answer[i] = new Answer();
            }

        }
    }
}
