using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace ExamOOP.Classes
{
    internal  class Questions
    {
        public string? Header { get; set; }
        public string? Body { get; set; }
        public int Mark { get; set; }
        public Answer[]? Answer { get; set; }
        public int CorrectAnswer { get; set; }

        public Questions()
        {
            Header = string.Empty;
            Body = string.Empty;
            Mark = 0;
            Answer = Array.Empty<Answer>();
        }

    }
}
